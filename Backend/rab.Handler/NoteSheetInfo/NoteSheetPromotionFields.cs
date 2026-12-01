using System.Threading;
using System.Threading.Tasks;
using rab.Models;

namespace Handler.NoteSheetInfo
{
    /// <summary>
    /// Promotion rank is now captured per member in NoteSheetReferenceEmployee.InformationJson
    /// (a "promotedRankId" value per member); the note-sheet-level fields are obsolete and cleared.
    /// The promotion date is the office order approval date, so it is no longer stored here either.
    /// </summary>
    internal static class NoteSheetPromotionFields
    {
        public static Task<string> ApplyAsync(Entity db, rab.Models.NoteSheetInfo model,
            rab.Models.NoteSheetInfo stored, CancellationToken ct)
        {
            model.PromotionPreviousRankId = null;
            model.PromotionPromotedRankId = null;
            model.PromotionDate = null;
            return Task.FromResult<string>(null);
        }
    }
}
