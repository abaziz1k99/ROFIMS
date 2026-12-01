using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using rab.Model.Enums;
using rab.Models;

namespace Handler.NoteSheetInfo
{
    /// <summary>
    /// Resolves a note-sheet's member-type tag (NoteSheetInfo.EmployeeTypeIds) from the record it
    /// was generated out of, so the value never depends on the client sending it back:
    ///
    ///   New / Inter posting → the linked Draft posting master's EmployeeTypeIds
    ///   Ex-BD Leave         → the leave applicant's EmployeeInfo.MemberType (a single id)
    ///   General             → not derivable; the member type is picked on the form
    ///
    /// Returns null when nothing can be resolved — callers keep whatever they already had.
    /// </summary>
    internal static class NoteSheetEmployeeTypeResolver
    {
        public static async Task<string> ResolveAsync(Entity db, rab.Models.NoteSheetInfo model, CancellationToken ct)
        {
            // New/Inter posting: the draft posting master owns the member types.
            if (model.DraftPostingMasterId is > 0)
            {
                var masterId = model.DraftPostingMasterId.Value;

                if (model.NoteSheetType == NoteSheetType.InterPosting)
                    return await db.DraftInterPostingMaster
                        .AsNoTracking()
                        .Where(m => m.Id == masterId)
                        .Select(m => m.EmployeeTypeIds)
                        .FirstOrDefaultAsync(ct);

                if (model.NoteSheetType == NoteSheetType.NewPosting)
                    return await db.DraftPostingMaster
                        .AsNoTracking()
                        .Where(m => m.Id == masterId)
                        .Select(m => m.EmployeeTypeIds)
                        .FirstOrDefaultAsync(ct);

                return null;
            }

            // Ex-BD Leave: a single member-type id — the applicant's MemberType.
            if (model.NoteSheetType == NoteSheetType.ExBDLeave && model.ExBdLeaveApplicationId is > 0)
            {
                var empId = await db.ExBdLeaveApplication
                    .AsNoTracking()
                    .Where(a => a.ExBdLeaveApplicationId == model.ExBdLeaveApplicationId.Value)
                    .Select(a => (int?)a.ApplicantEmployeeId)
                    .FirstOrDefaultAsync(ct);

                if (empId is > 0)
                {
                    var memberType = await db.EmployeeInfo
                        .AsNoTracking()
                        .Where(e => e.EmployeeID == empId.Value)
                        .Select(e => e.MemberType)
                        .FirstOrDefaultAsync(ct);

                    if (memberType is > 0)
                        return memberType.Value.ToString();
                }
            }

            return null;
        }
    }
}
