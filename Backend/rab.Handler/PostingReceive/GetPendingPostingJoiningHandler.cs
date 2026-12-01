using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.PostingReceive;
using rab.Model.Enums;
using rab.Models;

namespace Handler.PostingReceive;

public class GetPendingPostingJoiningHandler : IRequestHandler<GetPendingPostingJoiningRequest, List<VwPendingPostingJoining>>
{
    private readonly Entity _db;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;

    public GetPendingPostingJoiningHandler(
        Entity db,
        IIdentityUserRabUnitAccessQuery rabAccessQuery,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery)
    {
        _db = db;
        _rabAccessQuery = rabAccessQuery;
        _memberTypeAccessQuery = memberTypeAccessQuery;
    }

    public async Task<List<VwPendingPostingJoining>> Handle(GetPendingPostingJoiningRequest request, CancellationToken cancellationToken)
    {
        var query = await BuildScopedQueryAsync(
            _db, _rabAccessQuery, _memberTypeAccessQuery,
            request.PostingType, request.CurrentUserId, request.OnlyCancelled, cancellationToken,
            request.ScopeSide);

        return await query.ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Builds the scoped + ordered query over vw_PendingPostingJoining shared by the
    /// non-paged pending/cancelled list and the paginated cancelled-joinings endpoint.
    /// Applies the approval filter, the pending/cancelled split (by JoinStatus) and the
    /// caller's org-tree closure + member-type allowlist. Returns an ordered IQueryable
    /// so callers can either ToList it or apply Count + Skip/Take for server-side paging.
    /// </summary>
    public static async Task<IQueryable<VwPendingPostingJoining>> BuildScopedQueryAsync(
        Entity db,
        IIdentityUserRabUnitAccessQuery rabAccessQuery,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery,
        string postingType,
        string currentUserId,
        bool onlyCancelled,
        CancellationToken cancellationToken,
        PendingJoiningScopeSide scopeSide = PendingJoiningScopeSide.Both)
    {
        var query = db.VwPendingPostingJoining.AsNoTracking();

        query = query.Where(v => v.ApprovalStatus == ApprovalStatus.Approve);

        // Split the view by JoinStatus: cancelled joinings vs the active pending list.
        if (onlyCancelled)
            query = query.Where(v => v.JoinStatus == PostingJoinStatus.Cancel);
        else
            query = query.Where(v => v.JoinStatus == null || v.JoinStatus != PostingJoinStatus.Cancel);

        if (!string.IsNullOrWhiteSpace(postingType))
            query = query.Where(v => v.PostingType == postingType);

        // Org-tree scope filter. The closure already contains every descendant of the user's
        // picked nodes, so Contains matches a unit at any level (Unit / Wing / … / Sub-Section).
        //   • New posting  → DESTINATION only: in scope when the "Transfer To" unit is in scope.
        //   • Inter posting → which side(s) count depends on scopeSide:
        //       - Both        (report / cancelled list): "From RAB Unit" OR "Transfer To" in scope.
        //       - Destination (transfer-unit page): only "Transfer To" in scope (members coming IN).
        //       - Source      (HQ pending page): only "From RAB Unit" in scope (members leaving).
        //     "From RAB Unit" is the employee's current active placement, matched at ANY hierarchy
        //     level. A full-access caller's closure covers every unit, so any side still returns all.
        //
        // PERF: the closure can hold thousands of node ids. Translating it into SQL
        // (closure.Contains per row — previously six probes over ALL active service rows
        // for InterPosting) dominated the page's load time. The pending list itself is
        // small, so instead pull just the candidate keys and resolve scope in memory,
        // then filter by the (small) allowed PostingReceiveId list.
        if (!string.IsNullOrWhiteSpace(currentUserId))
        {
            var closure = await rabAccessQuery.GetAccessibleOrgNodeIdsAsync(currentUserId);
            if (closure is { Count: > 0 })
            {
                var closureSet = new HashSet<int>(closure);

                // Candidate keys come from the view's INNER-JOIN skeleton over the BASE
                // tables — deliberately NOT the view itself. The view decorates every row
                // with hierarchy walks and several OUTER APPLYs, so using it just to list
                // keys executed that whole plan a second time on every page load.
                var candidatesQuery =
                    from pr in db.PostingReceive.AsNoTracking()
                    join ns in db.NoteSheetInfo.AsNoTracking()
                        on (int?)pr.DraftPostingMasterId equals ns.DraftPostingMasterId
                    join pod in db.PostingOrderDetail.AsNoTracking()
                        on pr.EmployeeId equals pod.EmployeeId
                    join pom in db.PostingOrderMaster.AsNoTracking()
                        on pod.PostingOrderMasterId equals pom.Id
                    // Split / merge: the member's source notesheet is the line's NoteSheetId.
                    where (pod.NoteSheetId ?? pom.NoteSheetId) == ns.NoteSheetId
                        && pr.ReceiveStatus == PostingReceiveStatus.Pending
                        && ns.FinalApprovalStatus == ApprovalStatus.Approve
                        && !pom.IsDeleted
                        && pom.ApprovalStatus == ApprovalStatus.Approve
                        && !pod.IsDeleted
                        && (onlyCancelled
                            ? pod.JoinStatus == PostingJoinStatus.Cancel
                            : pod.JoinStatus == null || pod.JoinStatus != PostingJoinStatus.Cancel)
                    select new
                    {
                        PostingReceiveId = pr.Id,
                        pr.EmployeeId,
                        pr.TransferRabUnitId,
                        pom.PostingType
                    };

                if (!string.IsNullOrWhiteSpace(postingType))
                    candidatesQuery = candidatesQuery.Where(c => c.PostingType == postingType);

                var candidates = await candidatesQuery.ToListAsync(cancellationToken);

                // New posting is always destination-scoped; inter posting honors scopeSide.
                var isInter = postingType == NoteSheetType.InterPosting;
                var matchDestination = !isInter || scopeSide != PendingJoiningScopeSide.Source;
                var matchSource      = isInter  && scopeSide != PendingJoiningScopeSide.Destination;

                // Inter posting: employees whose CURRENT active placement is in scope,
                // resolved for just the candidate employees (small IN list). Skipped
                // entirely when the caller only wants the destination side.
                HashSet<int> fromScopedEmployees = null;
                if (matchSource && candidates.Count > 0)
                {
                    var candidateEmpIds = candidates.Select(c => c.EmployeeId).Distinct().ToList();
                    var activeServices = await db.PreviousRABServiceInfo
                        .AsNoTracking()
                        .Where(p => p.IsCurrentlyActive && candidateEmpIds.Contains(p.EmployeeID))
                        .Select(p => new
                        {
                            p.EmployeeID,
                            p.RABUnitCodeId, p.RABWingCodeId, p.RABBranchCodeId,
                            p.RABSubBranchCodeId, p.RABSectionCodeId, p.RABSubSectionCodeId
                        })
                        .ToListAsync(cancellationToken);

                    fromScopedEmployees = activeServices
                        .Where(p =>
                               (p.RABSubSectionCodeId != null && closureSet.Contains(p.RABSubSectionCodeId.Value))
                            || (p.RABSectionCodeId    != null && closureSet.Contains(p.RABSectionCodeId.Value))
                            || (p.RABSubBranchCodeId  != null && closureSet.Contains(p.RABSubBranchCodeId.Value))
                            || (p.RABBranchCodeId     != null && closureSet.Contains(p.RABBranchCodeId.Value))
                            || (p.RABWingCodeId       != null && closureSet.Contains(p.RABWingCodeId.Value))
                            || (p.RABUnitCodeId       != null && closureSet.Contains(p.RABUnitCodeId.Value)))
                        .Select(p => p.EmployeeID)
                        .ToHashSet();
                }

                var allowedReceiveIds = candidates
                    .Where(c =>
                        (matchDestination && c.TransferRabUnitId != null && closureSet.Contains(c.TransferRabUnitId.Value))
                        || (fromScopedEmployees != null && fromScopedEmployees.Contains(c.EmployeeId)))
                    .Select(c => c.PostingReceiveId)
                    .Distinct()
                    .ToList();

                // ALWAYS pin the result to the snapshot's allowed ids — even when every
                // candidate is in scope. Skipping the "no-op" filter would be fail-open:
                // a row that starts qualifying between this snapshot and the (deferred)
                // view execution — e.g. a concurrent approval or joining-cancel targeting
                // a unit outside the caller's closure — would then leak through with no
                // scope predicate at all. The id list is small, so the pin is cheap.
                query = allowedReceiveIds.Count == 0
                    ? query.Where(v => false)
                    : query.Where(v => allowedReceiveIds.Contains(v.PostingReceiveId));
            }

            var allowedMemberTypeIds = await memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(currentUserId);
            if (allowedMemberTypeIds is { Count: 0 })
            {
                // No member-type access configured = NO access (fail-closed) — matches the
                // serving / supernumerary lists and the user-create "empty = no access" rule.
                query = query.Where(v => false);
            }
            else if (allowedMemberTypeIds is { Count: > 0 })
            {
                // "All active types selected" = unrestricted; skip the filter so the
                // chip stays hidden and the predicate isn't a no-op overhead.
                var activeMemberTypeCount = await db.CommonCode
                    .AsNoTracking()
                    .CountAsync(c => c.CodeType == "EmployeeType" && c.Status == true, cancellationToken);
                if (allowedMemberTypeIds.Count < activeMemberTypeCount)
                {
                    // The view already surfaces EmployeeInfo.MemberType as MemberTypeId, so
                    // filter on it directly — no correlated EmployeeInfo EXISTS per row.
                    var mtIds = allowedMemberTypeIds;
                    query = query.Where(v => v.MemberTypeId != null && mtIds.Contains(v.MemberTypeId.Value));
                }
            }
        }

        return query
            .OrderByDescending(v => v.PostingOrderDate)
            .ThenBy(v => v.PostingOrderMasterId)
            .ThenBy(v => v.PostingReceiveId);
    }
}
