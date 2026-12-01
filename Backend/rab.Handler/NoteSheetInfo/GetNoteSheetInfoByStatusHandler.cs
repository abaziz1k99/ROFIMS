using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Handler.EmployeeInfo;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.NoteSheetInfo;
using Interfaces;
using rab.Model.Enums;
using rab.Models;

namespace Handler.NoteSheetInfo
{
    public class GetNoteSheetInfoByStatusHandler : IRequestHandler<GetNoteSheetInfoByStatus, IQueryable<rab.Models.NoteSheetInfo>>
    {
        private readonly INoteSheetInfo inotesheetinfo;
        private readonly Entity _db;
        private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;
        private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;

        public GetNoteSheetInfoByStatusHandler(
            INoteSheetInfo inotesheetinfo,
            Entity db,
            IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery,
            IIdentityUserRabUnitAccessQuery rabAccessQuery)
        {
            this.inotesheetinfo = inotesheetinfo;
            _db = db;
            _memberTypeAccessQuery = memberTypeAccessQuery;
            _rabAccessQuery = rabAccessQuery;
        }

        public async Task<IQueryable<rab.Models.NoteSheetInfo>> Handle(GetNoteSheetInfoByStatus request, CancellationToken cancellationToken)
        {
            List<rab.Models.NoteSheetInfo> list;

            if (!string.IsNullOrWhiteSpace(request.CurrentStatus))
                list = (await inotesheetinfo.FindByConditionAsync(x => x.CurrentStatus == request.CurrentStatus))
                    .OrderByDescending(x => x.NoteSheetId)
                    .ToList();
            else
                list = (await inotesheetinfo.FindAllAsync())
                    .OrderByDescending(x => x.NoteSheetId)
                    .ToList();

            // Applicant-employee access scope — ONLY for ExBDLeave notesheets and only
            // when a JWT user id is present. All other notesheet types (General /
            // NewPosting / InterPosting) and legacy/empty-user callers are untouched.
            if (string.Equals(request.NoteSheetType, NoteSheetType.ExBDLeave, System.StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(request.CurrentUserId))
            {
                var scope = await ApplicantEmployeeScopeResolver.ResolveAsync(
                    _db, _memberTypeAccessQuery, _rabAccessQuery, request.CurrentUserId, cancellationToken);

                if (scope.NoAccess)
                {
                    // Fail-closed: no member-type access → no ExBDLeave notesheets.
                    list = new List<rab.Models.NoteSheetInfo>();
                }
                else
                {
                    // Resolve the in-scope applicant EmployeeIDs among the candidate rows.
                    // A NoteSheetInfo with a null EmployeeId is excluded for a scoped user.
                    var applicantIds = list
                        .Where(n => n.EmployeeId.HasValue)
                        .Select(n => n.EmployeeId.Value)
                        .Distinct()
                        .ToList();

                    var inScopeApplicantIds = new HashSet<int>();
                    if (applicantIds.Count > 0)
                    {
                        // Member-type axis (fail-closed already handled above): applicant's
                        // MemberType ∈ allowed set.
                        var memberTypeOk = await _db.EmployeeInfo
                            .AsNoTracking()
                            .Where(e => applicantIds.Contains(e.EmployeeID)
                                && e.MemberType != null
                                && scope.AllowedMemberTypeIds.Contains(e.MemberType.Value))
                            .Select(e => e.EmployeeID)
                            .ToListAsync(cancellationToken);

                        inScopeApplicantIds = new HashSet<int>(memberTypeOk);

                        // Org axis: null = unrestricted; otherwise intersect with resolved set.
                        if (scope.AllowedEmployeeIds != null)
                            inScopeApplicantIds.IntersectWith(scope.AllowedEmployeeIds);
                    }

                    list = list
                        .Where(n => n.EmployeeId.HasValue && inScopeApplicantIds.Contains(n.EmployeeId.Value))
                        .ToList();
                }
            }
            // General / NewPosting / InterPosting: scope by the note-sheet's own EmployeeTypeIds
            // (the member types it targets) vs the user's allowed member types. Untagged note-sheets
            // (no EmployeeTypeIds) stay visible; tagged ones must overlap the user's allowed set.
            else if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
            {
                var allowedIds = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);
                var allowed = allowedIds != null ? new HashSet<int>(allowedIds) : new HashSet<int>();
                list = list.Where(n => IsMemberTypeVisible(n.EmployeeTypeIds, allowed)).ToList();
            }

            // Batch-check which notesheets already have a generated posting order
            var ids = list.Select(n => n.NoteSheetId).ToList();
            // Split / merge: a notesheet has a posting order when any order line came from it
            // (PostingOrderDetail.NoteSheetId) or it is an order's primary notesheet.
            var postedIds = await (
                    from d in _db.PostingOrderDetail
                    join p in _db.PostingOrderMaster on d.PostingOrderMasterId equals p.Id
                    where !p.IsDeleted && ids.Contains(d.NoteSheetId ?? p.NoteSheetId)
                    select d.NoteSheetId ?? p.NoteSheetId)
                .Union(_db.PostingOrderMaster
                    .Where(p => ids.Contains(p.NoteSheetId) && !p.IsDeleted)
                    .Select(p => p.NoteSheetId))
                .ToListAsync(cancellationToken);

            var postedSet = new HashSet<int>(postedIds);
            foreach (var ns in list)
                ns.HasPostingOrder = postedSet.Contains(ns.NoteSheetId);

            // Resolve member-type names for the Member Type column — ONE CommonCode query for all rows,
            // filled into the existing list response (no separate API call from the client).
            var typeIds = list
                .Where(n => !string.IsNullOrWhiteSpace(n.EmployeeTypeIds))
                .SelectMany(n => n.EmployeeTypeIds.Split(','))
                .Select(s => int.TryParse(s.Trim(), out var v) ? v : (int?)null)
                .Where(v => v.HasValue).Select(v => v.Value).Distinct().ToList();
            if (typeIds.Count > 0)
            {
                var nameRows = await _db.CommonCode.AsNoTracking()
                    .Where(c => typeIds.Contains(c.CodeId))
                    .Select(c => new { c.CodeId, c.CodeValueEN, c.CodeValueBN })
                    .ToListAsync(cancellationToken);
                var nameMap = nameRows.ToDictionary(
                    c => c.CodeId,
                    c => (En: c.CodeValueEN ?? "", Bn: c.CodeValueBN ?? c.CodeValueEN ?? ""));

                foreach (var ns in list)
                {
                    if (string.IsNullOrWhiteSpace(ns.EmployeeTypeIds)) continue;
                    var en = new List<string>();
                    var bn = new List<string>();
                    foreach (var part in ns.EmployeeTypeIds.Split(','))
                    {
                        if (int.TryParse(part.Trim(), out var id) && nameMap.TryGetValue(id, out var nm))
                        {
                            if (!string.IsNullOrEmpty(nm.En)) en.Add(nm.En);
                            if (!string.IsNullOrEmpty(nm.Bn)) bn.Add(nm.Bn);
                        }
                    }
                    ns.EmployeeTypeNames = string.Join(", ", en);
                    ns.EmployeeTypeNamesBN = string.Join(", ", bn);
                }
            }

            return list.AsQueryable();
        }

        /// <summary>
        /// True if the note-sheet's member types are visible to a user with the given allowed set.
        /// Untagged note-sheets (no EmployeeTypeIds) are visible to everyone; a tagged note-sheet
        /// is visible only when at least one of its member-type ids is in the allowed set.
        /// </summary>
        private static bool IsMemberTypeVisible(string employeeTypeIds, HashSet<int> allowed)
        {
            if (string.IsNullOrWhiteSpace(employeeTypeIds)) return true;
            foreach (var part in employeeTypeIds.Split(','))
                if (int.TryParse(part.Trim(), out var id) && allowed.Contains(id))
                    return true;
            return false;
        }
    }
}
