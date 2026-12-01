using System;
using MediatR;

namespace Queries.PermanentPostingMORecord
{
    /// <summary>
    /// Step-wise clearance workflow status for an employee:
    ///   PostedOut          — has a Permanent Posting (MO Change) / posted-out record
    ///   ClearanceNoteSheet — added to a clearance note-sheet (reference row carries PostedOutId)
    ///   ClearanceApproved  — that note-sheet is final-approved
    ///   ClearanceCancelled — the latest clearance note-sheet was cancelled (member is free again)
    /// </summary>
    public record GetEmployeeClearanceStatus(int EmployeeId) : IRequest<EmployeeClearanceStatusDto>;

    public class EmployeeClearanceStatusDto
    {
        public int EmployeeId { get; set; }
        public bool HasPostedOut { get; set; }
        public int? PostedOutId { get; set; }

        // ── Posted-out details, shown on the member profile's clearance chip ──
        /// <summary>MotherOrg.OrgId the member was posted to (PermanentPostingMORecord.PostingUnitId).</summary>
        public int? PostingUnitId { get; set; }
        /// <summary>Name of the unit the member was posted to.</summary>
        public string PostedUnit { get; set; }
        public string PostedUnitBN { get; set; }
        /// <summary>Expected release date from the posted-out record.</summary>
        public DateOnly? PossibleReleaseDate { get; set; }
        public bool HasClearanceNoteSheet { get; set; }
        public int? ClearanceNoteSheetId { get; set; }
        public string ClearanceNoteSheetNo { get; set; }
        public bool ClearanceApproved { get; set; }
        /// <summary>True when the latest clearance note-sheet was cancelled.</summary>
        public bool ClearanceCancelled { get; set; }
        /// <summary>None | PostedOut | ClearanceNoteSheet | ClearanceApproved | ClearanceCancelled — the furthest step reached.</summary>
        public string Step { get; set; }
    }
}
