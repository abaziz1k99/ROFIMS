#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only view: DraftPostingMaster + DraftPostingDetail + vw_EmployeeList + CommonCode (TransferRabUnit).
/// </summary>
[Table("vw_DraftPostingWithEmployees")]
public class VwDraftPostingWithEmployees
{
    public int DraftPostingMasterId { get; set; }
    public string DraftPostingNo { get; set; }
    public DateOnly DraftPostingDate { get; set; }
    public string DraftPostingStatus { get; set; }
    public int DraftPostingDetailId { get; set; }
    public int EmployeeId { get; set; }
    public int? TransferRabUnitId { get; set; }
    public string TransferRabUnitName { get; set; }
    public string TransferRabUnitNameBN { get; set; }
    public string Remarks { get; set; }
    public string SendingRemark { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(30)]
    public string SendingRemarkType { get; set; }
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
    public string MotherUnitDistrictName { get; set; }
    public string MotherUnitDistrictNameBN { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
}
