using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Repositories;

public class LeaveApplicationFilteredPaginatedQuery : ILeaveApplicationFilteredPaginatedQuery
{
    private readonly Entity _db;

    public LeaveApplicationFilteredPaginatedQuery(Entity db) => _db = db;

    public async Task<(List<LeaveApplication> Items, int TotalCount)> GetByStatusForUserPaginatedFilteredAsync(
        int? leaveApplicationStatusId,
        int currentUserEmployeeId,
        string typeFilter,
        LeaveApplicationFilterRequest filter,
        Pagination pagination,
        CancellationToken cancellationToken = default,
        int[] additionalStatusIds = null,
        string myDecisionFilter = null,
        bool includeReturned = false,
        bool onlyReturned = false)
    {
        var empId = currentUserEmployeeId;
        var statusId = leaveApplicationStatusId;
        var tf = typeFilter ?? "myApplication";
        // Combined status set: single statusId + any additional IDs. Empty set = no status filter.
        var statusSet = new HashSet<int>();
        if (statusId.HasValue) statusSet.Add(statusId.Value);
        if (additionalStatusIds != null) foreach (var s in additionalStatusIds) statusSet.Add(s);
        var statusIdsArr = statusSet.ToArray();
        var myDec = (myDecisionFilter ?? "").Trim().ToLowerInvariant();

        // An application is visible to the user when they are: applicant, applied-by, final approver, or any recommender on it.
        var baseQuery = from la in _db.LeaveApplication.AsNoTracking()
                        join emp in _db.EmployeeInfo.AsNoTracking() on la.ApplicantEmployeeId equals emp.EmployeeID
                        where (la.ApplicantEmployeeId == empId
                               || la.AppliedByEmployeeId == empId
                               || (la.FinalApproverId != null && la.FinalApproverId == empId)
                               || _db.LeaveApplicationRecommender.Any(r => r.LeaveApplicationId == la.LeaveApplicationId && r.EmployeeId == empId))
                              && (onlyReturned
                                      ? (la.LeaveApplicationStatusId == 1
                                         && _db.LeaveApplicationReturnHistory.Any(h => h.LeaveApplicationId == la.LeaveApplicationId))
                                      : (statusIdsArr.Length == 0
                                         || statusIdsArr.Contains(la.LeaveApplicationStatusId)
                                         || (includeReturned
                                             && la.LeaveApplicationStatusId == 1
                                             && _db.LeaveApplicationReturnHistory.Any(h => h.LeaveApplicationId == la.LeaveApplicationId))))
                              // myDecisionFilter narrows by the current user's own action (used with typeFilter='actionTakenByMe').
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
                                        // Final approver only when there are no still-pending recommenders ahead.
                                        (la.FinalApproverId != null && la.FinalApproverId == empId
                                            && !_db.LeaveApplicationRecommender.Any(r => r.LeaveApplicationId == la.LeaveApplicationId && r.Status == 1))
                                        // Or I am the lowest-sequence pending recommender.
                                        || _db.LeaveApplicationRecommender.Any(r => r.LeaveApplicationId == la.LeaveApplicationId
                                                                                  && r.EmployeeId == empId
                                                                                  && r.Status == 1
                                                                                  && r.SequenceNo == _db.LeaveApplicationRecommender
                                                                                        .Where(r2 => r2.LeaveApplicationId == la.LeaveApplicationId && r2.Status == 1)
                                                                                        .Min(r2 => r2.SequenceNo))
                                  )
                                  // 'myApplication' restricts to applications WHERE THE USER IS THE APPLICANT,
                                  // regardless of who keyed it in. Recommender/approver visibility belongs in
                                  // 'actionTakenByMe' / 'actionRequiredByMe', not here.
                                  : tf == "myApplication" ? la.ApplicantEmployeeId == empId
                                  : true)
                        select new { la, emp };

        if (filter != null)
        {
            var rab = (filter.RabId ?? "").Trim();
            if (rab.Length > 0)
                baseQuery = baseQuery.Where(x => x.emp.RABID != null && x.emp.RABID.Contains(rab));

            var svc = (filter.ServiceId ?? "").Trim();
            if (svc.Length > 0)
                baseQuery = baseQuery.Where(x => x.emp.ServiceId != null && x.emp.ServiceId.Contains(svc));

            if (filter.LeaveTypeId.HasValue && filter.LeaveTypeId.Value > 0)
                baseQuery = baseQuery.Where(x => x.la.LeaveTypeId == filter.LeaveTypeId.Value);

            if (filter.FromDate.HasValue)
                baseQuery = baseQuery.Where(x => x.la.FromDate >= filter.FromDate.Value);

            if (filter.ToDate.HasValue)
                baseQuery = baseQuery.Where(x => x.la.ToDate <= filter.ToDate.Value);
        }

        var totalCount = await baseQuery.CountAsync(cancellationToken);
        if (totalCount == 0)
            return (new List<LeaveApplication>(), 0);

        var pg = pagination ?? new Pagination();
        var pageNo = Math.Max(1, pg.page_no);
        var rowPerPage = Math.Max(1, Math.Min(100, (int)pg.row_per_page));
        var skip = (pageNo - 1) * rowPerPage;

        var items = await baseQuery
            .OrderByDescending(x => x.la.LeaveApplicationId)
            .Skip(skip)
            .Take(rowPerPage)
            .Select(x => x.la)
            .ToListAsync(cancellationToken);

        // Attach the current user's own recommender row(s) so the UI can show "My Decision".
        if (items.Count > 0)
        {
            var ids = items.Select(x => x.LeaveApplicationId).ToList();
            var rows = await _db.LeaveApplicationRecommender
                .AsNoTracking()
                .Where(r => ids.Contains(r.LeaveApplicationId) && r.EmployeeId == empId)
                .ToListAsync(cancellationToken);
            var byApp = rows.GroupBy(r => r.LeaveApplicationId).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var item in items)
            {
                item.Recommenders = byApp.TryGetValue(item.LeaveApplicationId, out var list) ? list : new List<LeaveApplicationRecommender>();
            }
        }

        return (items, totalCount);
    }
}
