using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.LeaveApplication;
using Interfaces;
using ViewModels;
using rab.Models;

namespace Handler.LeaveApplication
{
    public class GetLeaveApplicationByStatusForUserPaginatedHandler
        : IRequestHandler<GetLeaveApplicationByStatusForUserPaginated, (List<rab.Models.LeaveApplication> Items, int TotalCount)>
    {
        private readonly ILeaveApplicationFilteredPaginatedQuery _filteredQuery;
        private readonly Entity _db;

        public GetLeaveApplicationByStatusForUserPaginatedHandler(ILeaveApplicationFilteredPaginatedQuery filteredQuery, Entity db)
        {
            _filteredQuery = filteredQuery;
            _db = db;
        }

        public async Task<(List<rab.Models.LeaveApplication> Items, int TotalCount)> Handle(
            GetLeaveApplicationByStatusForUserPaginated request,
            CancellationToken cancellationToken)
        {
            var empId = request.CurrentUserEmployeeId;
            var statusId = request.LeaveApplicationStatusId;
            var typeFilter = request.TypeFilter ?? "myApplication";
            var pg = request.Pagination ?? new Pagination();
            var filter = request.Filter;
            // Combined status set: single statusId + any additional IDs. Empty set means "no status filter".
            var statusSet = new HashSet<int>();
            if (statusId.HasValue) statusSet.Add(statusId.Value);
            if (request.AdditionalStatusIds != null) foreach (var s in request.AdditionalStatusIds) statusSet.Add(s);
            var statusIdsArr = statusSet.ToArray();

            var hasFilter = filter != null && (
                !string.IsNullOrWhiteSpace(filter.RabId) ||
                !string.IsNullOrWhiteSpace(filter.ServiceId) ||
                (filter.LeaveTypeId.HasValue && filter.LeaveTypeId.Value > 0) ||
                filter.FromDate.HasValue ||
                filter.ToDate.HasValue);

            if (hasFilter)
            {
                var (fItems, fCount) = await _filteredQuery.GetByStatusForUserPaginatedFilteredAsync(
                    statusId, empId, typeFilter, filter, pg, cancellationToken, statusIdsArr, request.MyDecisionFilter, request.IncludeReturned, request.OnlyReturned);
                await AttachUserRecommendersAsync(fItems, empId, cancellationToken);
                await AttachReturnHistoryAsync(fItems, cancellationToken);
                return (fItems, fCount);
            }

            // No filter: same visibility rules as the filtered query (applicant / appliedBy / finalApprover / recommender).
            var tf = typeFilter;
            var myDec = (request.MyDecisionFilter ?? "").Trim().ToLowerInvariant();
            var includeReturned = request.IncludeReturned;
            var onlyReturned = request.OnlyReturned;
            var query = _db.LeaveApplication.AsNoTracking()
                .Where(la =>
                    (la.ApplicantEmployeeId == empId
                     || la.AppliedByEmployeeId == empId
                     || (la.FinalApproverId != null && la.FinalApproverId == empId)
                     || _db.LeaveApplicationRecommender.Any(r => r.LeaveApplicationId == la.LeaveApplicationId && r.EmployeeId == empId))
                    // Status predicate:
                    //   onlyReturned → must be currently returned (status=1 with return history)
                    //   else status filter ∪ optional returned-passthrough
                    && (onlyReturned
                            ? (la.LeaveApplicationStatusId == 1
                               && _db.LeaveApplicationReturnHistory.Any(h => h.LeaveApplicationId == la.LeaveApplicationId))
                            : (statusIdsArr.Length == 0
                               || statusIdsArr.Contains(la.LeaveApplicationStatusId)
                               || (includeReturned
                                   && la.LeaveApplicationStatusId == 1
                                   && _db.LeaveApplicationReturnHistory.Any(h => h.LeaveApplicationId == la.LeaveApplicationId))))
                    // When typeFilter='actionTakenByMe' AND a myDecisionFilter is provided, narrow by the user's own decision:
                    //   'approved' → I approved as final OR I recommended (recommender Status=2)
                    //   'declined' → I declined as final OR I declined as recommender (recommender Status=3)
                    && (myDec != "approved" || (la.ApprovedByEmployeeId == empId
                                                || _db.LeaveApplicationRecommender.Any(r => r.LeaveApplicationId == la.LeaveApplicationId && r.EmployeeId == empId && r.Status == 2)))
                    && (myDec != "declined" || (la.DeclinedByEmployeeId == empId
                                                || _db.LeaveApplicationRecommender.Any(r => r.LeaveApplicationId == la.LeaveApplicationId && r.EmployeeId == empId && r.Status == 3)))
                    && (tf == "applyForOther" ? (la.AppliedByEmployeeId == empId && la.ApplicantEmployeeId != empId)
                        : tf == "actionTakenByMe" ? ((la.ProcessType ?? "") != "manual"
                                                     && (la.ApprovedByEmployeeId == empId
                                                         || la.DeclinedByEmployeeId == empId
                                                         || _db.LeaveApplicationRecommender.Any(r => r.LeaveApplicationId == la.LeaveApplicationId && r.EmployeeId == empId && (r.Status == 2 || r.Status == 3))))
                        : tf == "actionRequiredByMe" ? (
                              (la.FinalApproverId != null && la.FinalApproverId == empId
                                  && !_db.LeaveApplicationRecommender.Any(r => r.LeaveApplicationId == la.LeaveApplicationId && r.Status == 1))
                              || _db.LeaveApplicationRecommender.Any(r => r.LeaveApplicationId == la.LeaveApplicationId
                                                                          && r.EmployeeId == empId
                                                                          && r.Status == 1
                                                                          && r.SequenceNo == _db.LeaveApplicationRecommender
                                                                                .Where(r2 => r2.LeaveApplicationId == la.LeaveApplicationId && r2.Status == 1)
                                                                                .Min(r2 => r2.SequenceNo)))
                        // 'myApplication' restricts to applications where the user IS the applicant (regardless
                        // of who keyed them in). Recommender/approver visibility belongs in the action-* views.
                        : tf == "myApplication" ? la.ApplicantEmployeeId == empId
                        : true));

            var totalCount = await query.CountAsync(cancellationToken);
            if (totalCount == 0)
                return (new List<rab.Models.LeaveApplication>(), 0);

            var pageNo = Math.Max(1, pg.page_no);
            var rowPerPage = Math.Max(1, Math.Min(100, (int)pg.row_per_page));
            var skip = (pageNo - 1) * rowPerPage;

            var items = await query
                .OrderByDescending(la => la.LeaveApplicationId)
                .Skip(skip)
                .Take(rowPerPage)
                .ToListAsync(cancellationToken);

            // Attach the current user's own recommender row(s) so the UI can show "My Decision"
            // for the Action-Taken-by-Me view without having to re-query each row.
            await AttachUserRecommendersAsync(items, empId, cancellationToken);
            await AttachReturnHistoryAsync(items, cancellationToken);

            return (items, totalCount);
        }

        /// <summary>
        /// Loads each item's return-history rows so the list UI can show who returned the
        /// application and when. Cheap batched query — typically 0-2 rows per app.
        /// </summary>
        private async Task AttachReturnHistoryAsync(List<rab.Models.LeaveApplication> items, CancellationToken cancellationToken)
        {
            if (items == null || items.Count == 0) return;
            var ids = items.Select(x => x.LeaveApplicationId).ToList();
            var rows = await _db.LeaveApplicationReturnHistory
                .AsNoTracking()
                .Where(h => ids.Contains(h.LeaveApplicationId))
                .ToListAsync(cancellationToken);
            var byApp = rows.GroupBy(h => h.LeaveApplicationId).ToDictionary(g => g.Key, g => g.OrderByDescending(h => h.ReturnedDate).ToList());
            foreach (var item in items)
            {
                item.ReturnHistory = byApp.TryGetValue(item.LeaveApplicationId, out var list) ? list : new List<rab.Models.LeaveApplicationReturnHistory>();
            }
        }

        /// <summary>
        /// Loads the full recommender chain for each application so the UI can render the Approval
        /// Flow column and decide whether the applicant can still edit/delete (i.e. the chain hasn't
        /// moved). The current-user-only optimization is gone because list-level edit gating needs
        /// to know if *any* recommender has acted, not just the viewer.
        /// </summary>
        private async Task AttachUserRecommendersAsync(List<rab.Models.LeaveApplication> items, int empId, CancellationToken cancellationToken)
        {
            if (items == null || items.Count == 0) return;
            var ids = items.Select(x => x.LeaveApplicationId).ToList();
            var rows = await _db.LeaveApplicationRecommender
                .AsNoTracking()
                .Where(r => ids.Contains(r.LeaveApplicationId))
                .ToListAsync(cancellationToken);
            var byApp = rows.GroupBy(r => r.LeaveApplicationId).ToDictionary(g => g.Key, g => g.OrderBy(r => r.SequenceNo).ToList());
            foreach (var item in items)
            {
                item.Recommenders = byApp.TryGetValue(item.LeaveApplicationId, out var list) ? list : new List<rab.Models.LeaveApplicationRecommender>();
            }
        }
    }
}
