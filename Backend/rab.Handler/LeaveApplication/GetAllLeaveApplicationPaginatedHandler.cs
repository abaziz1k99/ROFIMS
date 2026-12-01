using Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.LeaveApplication;
using ViewModels;
using rab.Models;

namespace Handler.LeaveApplication
{
    /// <summary>
    /// Returns leave applications for the admin history view, scoped to the caller's
    /// accessible org-tree closure + member-type allowlist when a CurrentUserId is set.
    /// Attaches the full Recommenders chain to each item so the UI can render the chain inline.
    /// </summary>
    public class GetAllLeaveApplicationPaginatedHandler
        : IRequestHandler<GetAllLeaveApplicationPaginated, (List<rab.Models.LeaveApplication> Items, int TotalCount)>
    {
        private readonly Entity _db;
        private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;
        private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;

        public GetAllLeaveApplicationPaginatedHandler(
            Entity db,
            IIdentityUserRabUnitAccessQuery rabAccessQuery,
            IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery)
        {
            _db = db;
            _rabAccessQuery = rabAccessQuery;
            _memberTypeAccessQuery = memberTypeAccessQuery;
        }

        public async Task<(List<rab.Models.LeaveApplication> Items, int TotalCount)> Handle(
            GetAllLeaveApplicationPaginated request,
            CancellationToken cancellationToken)
        {
            var pg = request.Pagination ?? new Pagination();
            var statusIds = request.StatusIds ?? Array.Empty<int>();
            var filter = request.Filter;

            var query = from la in _db.LeaveApplication.AsNoTracking()
                        join emp in _db.EmployeeInfo.AsNoTracking() on la.ApplicantEmployeeId equals emp.EmployeeID
                        where (statusIds.Length == 0 || statusIds.Contains(la.LeaveApplicationStatusId))
                        select new { la, emp };

            if (filter != null)
            {
                var rab = (filter.RabId ?? "").Trim();
                if (rab.Length > 0)
                    query = query.Where(x => x.emp.RABID != null && x.emp.RABID.Contains(rab));

                var svc = (filter.ServiceId ?? "").Trim();
                if (svc.Length > 0)
                    query = query.Where(x => x.emp.ServiceId != null && x.emp.ServiceId.Contains(svc));

                if (filter.LeaveTypeId.HasValue && filter.LeaveTypeId.Value > 0)
                    query = query.Where(x => x.la.LeaveTypeId == filter.LeaveTypeId.Value);

                if (filter.FromDate.HasValue)
                    query = query.Where(x => x.la.FromDate >= filter.FromDate.Value);

                if (filter.ToDate.HasValue)
                    query = query.Where(x => x.la.ToDate <= filter.ToDate.Value);
            }

            // ── Access scope: org-tree + member-type ────────────────────────
            // Mirrors the recipe used by every /employee-reports endpoint —
            // OR-chain the caller's accessible closure across all hierarchy
            // fields on PreviousRABServiceInfo to derive allowed EmployeeIDs,
            // plus a member-type allowlist filter on EmployeeInfo.MemberType.
            if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
            {
                var closure = await _rabAccessQuery.GetAccessibleOrgNodeIdsAsync(request.CurrentUserId);
                if (closure is { Count: > 0 })
                {
                    var allowedEmployeeIds = await _db.PreviousRABServiceInfo
                        .AsNoTracking()
                        .Where(p => p.IsCurrentlyActive
                                    && (
                                           (p.RABSubSectionCodeId != null && closure.Contains(p.RABSubSectionCodeId.Value))
                                        || (p.RABSectionCodeId    != null && closure.Contains(p.RABSectionCodeId.Value))
                                        || (p.RABSubBranchCodeId  != null && closure.Contains(p.RABSubBranchCodeId.Value))
                                        || (p.RABBranchCodeId     != null && closure.Contains(p.RABBranchCodeId.Value))
                                        || (p.RABWingCodeId       != null && closure.Contains(p.RABWingCodeId.Value))
                                        || (p.RABUnitCodeId       != null && closure.Contains(p.RABUnitCodeId.Value))
                                       ))
                        .Select(p => p.EmployeeID)
                        .Distinct()
                        .ToListAsync(cancellationToken);
                    query = query.Where(x => allowedEmployeeIds.Contains(x.emp.EmployeeID));
                }

                var allowedMemberTypeIds = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);
                if (allowedMemberTypeIds is { Count: > 0 })
                {
                    // "All active types selected" = unrestricted; short-circuit so
                    // the predicate isn't a costly no-op.
                    var activeMemberTypeCount = await _db.CommonCode
                        .AsNoTracking()
                        .CountAsync(c => c.CodeType == "EmployeeType" && c.Status == true, cancellationToken);
                    if (allowedMemberTypeIds.Count < activeMemberTypeCount)
                    {
                        var mtIds = allowedMemberTypeIds;
                        query = query.Where(x => x.emp.MemberType != null && mtIds.Contains(x.emp.MemberType.Value));
                    }
                }
            }

            var totalCount = await query.CountAsync(cancellationToken);
            if (totalCount == 0)
                return (new List<rab.Models.LeaveApplication>(), 0);

            var pageNo = Math.Max(1, pg.page_no);
            var rowPerPage = Math.Max(1, Math.Min(100, (int)pg.row_per_page));
            var skip = (pageNo - 1) * rowPerPage;

            var items = await query
                .OrderByDescending(x => x.la.LeaveApplicationId)
                .Skip(skip)
                .Take(rowPerPage)
                .Select(x => x.la)
                .ToListAsync(cancellationToken);

            // Attach the full Recommenders chain (all recommenders, not just the current user's).
            if (items.Count > 0)
            {
                var ids = items.Select(x => x.LeaveApplicationId).ToList();
                var recRows = await _db.LeaveApplicationRecommender
                    .AsNoTracking()
                    .Where(r => ids.Contains(r.LeaveApplicationId))
                    .ToListAsync(cancellationToken);
                var byApp = recRows.GroupBy(r => r.LeaveApplicationId).ToDictionary(g => g.Key, g => g.OrderBy(r => r.SequenceNo).ToList());
                foreach (var item in items)
                {
                    item.Recommenders = byApp.TryGetValue(item.LeaveApplicationId, out var list) ? list : new List<LeaveApplicationRecommender>();
                }
            }

            return (items, totalCount);
        }
    }
}
