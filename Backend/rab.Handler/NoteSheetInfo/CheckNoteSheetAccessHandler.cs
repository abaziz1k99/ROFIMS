using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Handler.EmployeeInfo;
using Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.NoteSheetInfo;
using rab.Model.Enums;
using rab.Models;

namespace Handler.NoteSheetInfo
{
    /// <summary>
    /// Decides whether the current user may view a single note-sheet. The rule is the
    /// SAME one the list applies in <see cref="GetNoteSheetInfoByStatusHandler"/>, so a
    /// note-sheet that is hidden from a user in the list can no longer be opened directly
    /// by guessing / editing its id (IDOR). Fail-closed: unknown = denied.
    /// </summary>
    public class CheckNoteSheetAccessHandler : IRequestHandler<CheckNoteSheetAccess, bool>
    {
        private readonly INoteSheetInfo _noteSheetInfo;
        private readonly Entity _db;
        private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;
        private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;
        private readonly IIdentityUserMappingQuery _mappingQuery;

        public CheckNoteSheetAccessHandler(
            INoteSheetInfo noteSheetInfo,
            Entity db,
            IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery,
            IIdentityUserRabUnitAccessQuery rabAccessQuery,
            IIdentityUserMappingQuery mappingQuery)
        {
            _noteSheetInfo = noteSheetInfo;
            _db = db;
            _memberTypeAccessQuery = memberTypeAccessQuery;
            _rabAccessQuery = rabAccessQuery;
            _mappingQuery = mappingQuery;
        }

        public async Task<bool> Handle(CheckNoteSheetAccess request, CancellationToken cancellationToken)
        {
            // No JWT user id → unrestricted (legacy/internal callers), matching the list handlers.
            if (string.IsNullOrWhiteSpace(request.CurrentUserId))
                return true;

            var noteSheet = (await _noteSheetInfo.FindByConditionAsync(x => x.NoteSheetId == request.NoteSheetId))
                .FirstOrDefault();
            if (noteSheet == null)
                return false;

            // ── Participant exception ──
            // Anyone in this note-sheet's own approval chain (preparer / initiator /
            // recommender / final approver) may always view it, regardless of scope.
            var employeeId = await _mappingQuery.GetEmployeeIdByUserIdAsync(request.CurrentUserId);
            if (employeeId is > 0 && IsParticipant(noteSheet, employeeId.Value))
                return true;

            // ── Applicant-employee scope for ExBDLeave ──
            // (member-type allowlist + org-tree closure), identical to the list.
            if (string.Equals(noteSheet.NoteSheetType, NoteSheetType.ExBDLeave, StringComparison.OrdinalIgnoreCase))
            {
                var scope = await ApplicantEmployeeScopeResolver.ResolveAsync(
                    _db, _memberTypeAccessQuery, _rabAccessQuery, request.CurrentUserId, cancellationToken);

                if (scope.NoAccess) return false;                 // fail-closed: no member-type access
                if (!noteSheet.EmployeeId.HasValue) return false; // scoped user cannot see applicant-less rows

                var appId = noteSheet.EmployeeId.Value;

                var memberTypeOk = await _db.EmployeeInfo.AsNoTracking()
                    .AnyAsync(e => e.EmployeeID == appId
                        && e.MemberType != null
                        && scope.AllowedMemberTypeIds.Contains(e.MemberType.Value), cancellationToken);
                if (!memberTypeOk) return false;

                // Org axis: null = unrestricted; otherwise applicant must fall inside the closure.
                if (scope.AllowedEmployeeIds != null && !scope.AllowedEmployeeIds.Contains(appId))
                    return false;

                return true;
            }

            // ── General / NewPosting / InterPosting ──
            // Scope by the note-sheet's own member types vs the user's allowed member types.
            // Untagged note-sheets stay visible; tagged ones must overlap the allowed set.
            var allowedIds = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);
            var allowed = allowedIds != null ? new HashSet<int>(allowedIds) : new HashSet<int>();
            return IsMemberTypeVisible(noteSheet.EmployeeTypeIds, allowed);
        }

        /// <summary>True when the given employee is anywhere in the note-sheet's approval chain.</summary>
        private static bool IsParticipant(rab.Models.NoteSheetInfo ns, int employeeId)
        {
            if (ns.PreparedByEmployeeId == employeeId) return true;
            if (ns.InitiatorId == employeeId) return true;
            if (ns.FinalApprovalId == employeeId) return true;

            if (!string.IsNullOrWhiteSpace(ns.RecommendersJson))
            {
                try
                {
                    using var doc = JsonDocument.Parse(ns.RecommendersJson);
                    if (doc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var el in doc.RootElement.EnumerateArray())
                        {
                            if (TryReadRecommenderId(el, out var recId) && recId == employeeId)
                                return true;
                        }
                    }
                }
                catch { /* malformed JSON → treat as no recommender match */ }
            }
            return false;
        }

        /// <summary>Reads recomender_id from a recommender JSON object, tolerating number or string.</summary>
        private static bool TryReadRecommenderId(JsonElement el, out int id)
        {
            id = 0;
            if (el.ValueKind != JsonValueKind.Object) return false;
            if (!el.TryGetProperty("recomender_id", out var idEl)) return false;
            if (idEl.ValueKind == JsonValueKind.Number && idEl.TryGetInt32(out id)) return true;
            if (idEl.ValueKind == JsonValueKind.String && int.TryParse(idEl.GetString(), out id)) return true;
            return false;
        }

        /// <summary>
        /// Mirrors GetNoteSheetInfoByStatusHandler.IsMemberTypeVisible: untagged note-sheets
        /// (no EmployeeTypeIds) are visible to everyone; a tagged note-sheet is visible only
        /// when at least one of its member-type ids is in the allowed set.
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
