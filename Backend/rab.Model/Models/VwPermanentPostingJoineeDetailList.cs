#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only view: PermanentPostingJoineeDetail + PermanentPostingMORecord + EmployeeInfo + CommonCode + MotherOrg.
/// </summary>
[Table("vw_PermanentPostingJoineeDetailList")]
public class VwPermanentPostingJoineeDetailList
{
    public int Id { get; set; }
    public int? PermanentPostingMORecordId { get; set; }
    public bool IsAddedInNewJoineeDataEntry { get; set; }
    public int? EmployeeId { get; set; }
    public string ServiceId { get; set; }
    public string PreviousRabId { get; set; }
    public string NameBangla { get; set; }
    public string JoiningOrderNo { get; set; }
    public DateOnly? JoiningOrderDate { get; set; }
    public DateOnly? PossibleJoiningDate { get; set; }
    public string JoiningOrderFilesReferences { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public string LastUpdatedBy { get; set; }
    public DateTimeOffset? Lastupdate { get; set; }

    // Standalone or Linked
    public string LinkStatus { get; set; }

    // Parent Record
    public string ParentRecordNo { get; set; }

    // Posted Out Employee (from parent record)
    public int? PostedOutEmployeeId { get; set; }
    public string PostedOutServiceId { get; set; }
    public string PostedOutNameBN { get; set; }
    public string PostedOutNameEN { get; set; }
    public string PostedOutRank { get; set; }
    public string PostedOutRankBN { get; set; }
    public string PostedOutRabUnit { get; set; }
    public string PostedOutRabUnitBN { get; set; }

    // Mother Org
    public int? MotherOrgId { get; set; }
    public string MotherOrgName { get; set; }
    public string MotherOrgNameBN { get; set; }

    // Mother Org Unit
    public int? MotherOrgUnitId { get; set; }
    public string MotherOrgUnitName { get; set; }
    public string MotherOrgUnitNameBN { get; set; }

    // Member Type
    public int? MemberType { get; set; }
    public string MemberTypeName { get; set; }
    public string MemberTypeNameBN { get; set; }

    // Prefix
    public int? PrefixId { get; set; }
    public string PrefixName { get; set; }
    public string PrefixNameBN { get; set; }

    // Rank
    public int? Rank { get; set; }
    public string RankName { get; set; }
    public string RankNameBN { get; set; }

    // Corps
    public int? Corps { get; set; }
    public string CorpsName { get; set; }
    public string CorpsNameBN { get; set; }

    // Trade
    public int? Trade { get; set; }
    public string TradeName { get; set; }
    public string TradeNameBN { get; set; }
}
