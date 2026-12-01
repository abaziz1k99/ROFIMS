#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only view: DraftInterPostingMaster + DraftInterPostingDetail + vw_EmployeeList + CommonCode (TransferRabUnit).
/// </summary>
[Table("vw_DraftInterPostingWithEmployees")]
public class VwDraftInterPostingWithEmployees
{
    public int DraftInterPostingMasterId { get; set; }
    public string DraftInterPostingNo { get; set; }
    public DateOnly DraftInterPostingDate { get; set; }
    public string DraftInterPostingStatus { get; set; }
    public int DraftInterPostingDetailId { get; set; }
    public int EmployeeId { get; set; }

    [NotMapped]
    public string ApprovedPreviousWorkplace { get; set; }
    [NotMapped]
    public string ApprovedPreviousWorkplaceBN { get; set; }
    public int? TransferRabUnitId { get; set; }
    public string TransferRabUnitName { get; set; }
    public string TransferRabUnitNameBN { get; set; }
    public string Remarks { get; set; }
    public string SendingRemark { get; set; }
    public string InterPostingRemark { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(30)]
    public string InterPostingRemarkType { get; set; }
    public string IsSendingNotesheetStatus { get; set; }
    public string ServiceId { get; set; }
    public string PrefixName { get; set; }
    public string PrefixNameBN { get; set; }
    public string FullNameEN { get; set; }
    public string FullNameBN { get; set; }
    public string RabID { get; set; }
    public string RankName { get; set; }
    public string RankNameBN { get; set; }
    public string CorpsName { get; set; }
    public string CorpsNameBN { get; set; }
    public string TradeName { get; set; }
    public string TradeNameBN { get; set; }
    public string TradeRemarks { get; set; }
    public string SpecialQualifications { get; set; }
    public string SpecialQualificationsBN { get; set; }
    public string ProfessionalQualification { get; set; }
    public string ProfessionalQualificationBN { get; set; }
    public string GallantryAwardsDecoration { get; set; }
    public string GallantryAwardsDecorationBN { get; set; }
    public string MotherUnitName { get; set; }
    public string MotherUnitNameBN { get; set; }
    public DateOnly? JoiningDateInRAB { get; set; }
    public int? RankSortOrder { get; set; }
    public int? MotherOrgSortOrder { get; set; }
    public string PermanentDistrictName { get; set; }
    public string PermanentDistrictNameBN { get; set; }
    public string SpousePermanentDistrictName { get; set; }
    public string SpousePermanentDistrictNameBN { get; set; }
    public string MotherOrgLocationName { get; set; }
    public string MotherOrgLocationNameBN { get; set; }
    // Mother unit district (EmployeeInfo.LastMotherUnitDistrictId, MotherOrg fallback)
    public string MotherUnitDistrictName { get; set; }
    public string MotherUnitDistrictNameBN { get; set; }
    public string PreviousRabUnits { get; set; }
    public string PreviousRabUnitsBN { get; set; }
    // পূর্ববতী কর্মস্থল অংশ ২: '/'-joined chain of the member's RAB postings
    // (deepest node each), oldest→present, from PreviousRABServiceInfo.
    public string PrevRabServiceChain { get; set; }
    public string PrevRabServiceChainBN { get; set; }
    public int? PresentRabUnitId { get; set; }
    public string PresentRabUnitName { get; set; }
    public string PresentRabUnitNameBN { get; set; }
    public string PresentRabWingName { get; set; }
    public string PresentRabWingNameBN { get; set; }
    public string PresentRabBranchName { get; set; }
    public string PresentRabBranchNameBN { get; set; }
    public string PresentRabSubBranchName { get; set; }
    public string PresentRabSubBranchNameBN { get; set; }
    public string PresentRabSectionName { get; set; }
    public string PresentRabSectionNameBN { get; set; }
    public string PresentRabSubSectionName { get; set; }
    public string PresentRabSubSectionNameBN { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
}
