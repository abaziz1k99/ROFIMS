#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only view: PermanentPostingMORecord + EmployeeInfo + CommonCode + MotherOrg.
/// </summary>
[Table("vw_PermanentPostingMORecordList")]
public class VwPermanentPostingMORecordList
{
    public int Id { get; set; }
    public string RecordNo { get; set; }
    public int? PostedOutEmployeeId { get; set; }
    public int? PostingUnitId { get; set; }
    public string PostingOrderNo { get; set; }
    public DateOnly? PostingOrderDate { get; set; }
    public DateOnly? PossibleReleaseDate { get; set; }
    public bool? IsReliever { get; set; }
    public string RelieverNotGivenReason { get; set; }
    public bool? IsTransferWithoutReliever { get; set; }
    public int? RelieverEmployeeId { get; set; }
    public bool? NoteSheetClearance { get; set; }
    public DateOnly? NSClearanceDate { get; set; }
    public bool? ClearanceGiven { get; set; }
    public DateOnly? ClearanceGivenDate { get; set; }
    public string OrderFormat { get; set; }
    public string PostingOrderFilesReferences { get; set; }
    public string Status { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public string LastUpdatedBy { get; set; }
    public DateTimeOffset? Lastupdate { get; set; }

    // Posted Out Employee display fields (EN)
    /// <summary>Posted-out member's PRESENT battalion (current active RAB service row).</summary>
    public int? PostedOutRabUnitId { get; set; }
    public string PostedOutRabUnit { get; set; }
    public string PostedOutRabUnitBN { get; set; }
    /// <summary>Posted-out employee's MemberType CodeId — member-type access filter.</summary>
    public int? PostedOutMemberType { get; set; }
    public string PostedOutName { get; set; }
    public string PostedOutRabId { get; set; }
    public string PostedOutServiceId { get; set; }
    public string PostedOutPrefix { get; set; }
    public string PostedOutRank { get; set; }
    public string PostedOutCorps { get; set; }
    public string PostedOutTrade { get; set; }

    // Posted Out Employee display fields (BN)
    public string PostedOutNameBN { get; set; }
    public string PostedOutPrefixBN { get; set; }
    public string PostedOutRankBN { get; set; }
    public string PostedOutCorpsBN { get; set; }
    public string PostedOutTradeBN { get; set; }

    // Posting Unit
    public string PostingUnitName { get; set; }
    public string PostingUnitNameBN { get; set; }

    // Reliever Employee display fields
    public string RelieverServiceId { get; set; }
    public string RelieverPrefix { get; set; }
    public string RelieverPrefixBN { get; set; }
}
