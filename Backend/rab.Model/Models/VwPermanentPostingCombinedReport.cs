#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only view: PermanentPostingMORecord + EmployeeInfo (Posted Out) + PermanentPostingJoineeDetail + lookups.
/// </summary>
[Table("vw_PermanentPostingCombinedReport")]
public class VwPermanentPostingCombinedReport
{
    public int Id { get; set; }
    public string PostingOrderNo { get; set; }
    public DateOnly? PostingOrderDate { get; set; }
    public DateOnly? PossibleReleaseDate { get; set; }
    public bool? IsReliever { get; set; }

    // Posted Out Employee (EN)
    /// <summary>Posted-out member's PRESENT battalion (current active RAB service row).</summary>
    public int? PostedOutRabUnitId { get; set; }
    public string PostedOutRabUnit { get; set; }
    public string PostedOutRabUnitBN { get; set; }
    /// <summary>Posted-out employee's MemberType CodeId — member-type access filter.</summary>
    public int? PostedOutMemberType { get; set; }
    public string PostedOutName { get; set; }
    public string PostedOutServiceId { get; set; }
    public string PostedOutPrefix { get; set; }

    // Posted Out Employee (BN)
    public string PostedOutNameBN { get; set; }
    public string PostedOutPrefixBN { get; set; }

    // Joinee Detail
    public int? JoineeDetailId { get; set; }
    public bool? IsAddedInNewJoineeDataEntry { get; set; }
    public string RelieverServiceId { get; set; }
    public string RelieverNameBangla { get; set; }

    // Reliever Prefix
    public string RelieverPrefix { get; set; }
    public string RelieverPrefixBN { get; set; }

    // Mother Org
    public string MotherOrgName { get; set; }
    public string MotherOrgNameBN { get; set; }

    // Mother Org Unit
    public string MotherOrgUnitName { get; set; }
    public string MotherOrgUnitNameBN { get; set; }

    // Member Type
    public string MemberTypeName { get; set; }
    public string MemberTypeNameBN { get; set; }

    // Rank
    public string RankName { get; set; }
    public string RankNameBN { get; set; }

    // Corps
    public string CorpsName { get; set; }
    public string CorpsNameBN { get; set; }

    // Trade
    public string TradeName { get; set; }
    public string TradeNameBN { get; set; }
}
