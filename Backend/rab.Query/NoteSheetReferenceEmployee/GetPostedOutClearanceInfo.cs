using System;
using MediatR;

namespace Queries.NoteSheetReferenceEmployee
{
    /// <summary>
    /// For a clearance-subject General note-sheet: resolves the employee's posted-out record id
    /// (PermanentPostingMORecord.Id) and whether that posted-out member is already referenced in
    /// another note-sheet. ExcludeNoteSheetId lets edit mode ignore the note-sheet being edited.
    /// </summary>
    public record GetPostedOutClearanceInfo(int EmployeeId, int? ExcludeNoteSheetId)
        : IRequest<PostedOutClearanceInfoDto>;

    public class PostedOutClearanceInfoDto
    {
        public int EmployeeId { get; set; }
        /// <summary>PermanentPostingMORecord.Id for this posted-out member (null when none exists).</summary>
        public int? PostedOutId { get; set; }
        public bool HasPostedOut { get; set; }
        /// <summary>
        /// The posted-out record's Posting Unit — the mother-organization transfer destination
        /// (MotherOrg of PermanentPostingMORecord.PostingUnitId). Shown as a members-table column
        /// for clearance-subject note-sheets.
        /// </summary>
        public int? PostingUnitId { get; set; }
        public string PostingUnitName { get; set; }
        public string PostingUnitNameBN { get; set; }
        /// <summary>
        /// Reliever of the posted-out member (PermanentPostingJoineeDetail), resolved the same way
        /// as vw_ReportLongStayNominalRoll: the joined EmployeeInfo row wins, falling back to the
        /// typed-in joinee-detail values before the reliever has joined.
        /// </summary>
        public string RelieverName { get; set; }
        public string RelieverNameBN { get; set; }
        public string RelieverRank { get; set; }
        public string RelieverRankBN { get; set; }
        public string RelieverCorps { get; set; }
        public string RelieverCorpsBN { get; set; }
        public string RelieverTrade { get; set; }
        public string RelieverTradeBN { get; set; }
        /// <summary>Reliever's EmployeeInfo.JoiningDate — set only once the reliever has joined.</summary>
        public DateOnly? RelieverJoiningDate { get; set; }
        /// <summary>
        /// Set when this posted-out member is already referenced in another note-sheet that is
        /// NOT cancelled. Cancelled clearance note-sheets are ignored so the member can be re-added.
        /// </summary>
        public int? UsedInNoteSheetId { get; set; }
        public string UsedInNoteSheetNo { get; set; }
        /// <summary>True when the blocking note-sheet is final-approved (hard block — cannot re-add).</summary>
        public bool UsedInNoteSheetApproved { get; set; }
        /// <summary>
        /// True when the member was previously in a CANCELLED clearance note-sheet (and no live one
        /// blocks it). The member can still be added, but the UI should warn about the re-add.
        /// </summary>
        public bool HasCancelledNoteSheet { get; set; }
        public string CancelledNoteSheetNo { get; set; }
    }
}
