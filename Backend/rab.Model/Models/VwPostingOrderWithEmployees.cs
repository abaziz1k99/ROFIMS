#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("vw_PostingOrderWithEmployees")]
public class VwPostingOrderWithEmployees
{
    // ── Master ──────────────────────────────────────────────
    public int PostingOrderMasterId { get; set; }
    public string PostingOrderNo { get; set; }
    public DateOnly PostingOrderDate { get; set; }
    public string PostingType { get; set; }
    public int NoteSheetId { get; set; }
    public int? RefPostingOrderMasterId { get; set; }
    public string ReferenceNumber { get; set; }
    public string Subject { get; set; }
    public string MainText { get; set; }
    public string SubText { get; set; }
    public string TextType { get; set; }
    public string FilesReferences { get; set; }
    public string Status { get; set; }
    public string MasterRemarks { get; set; }
    public string FooterText { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }

    // ── NoteSheet ───────────────────────────────────────────
    public string NoteSheetNo { get; set; }
    public int? NsTextType { get; set; }
    public int? DraftPostingMasterId { get; set; }

    // ── Detail ──────────────────────────────────────────────
    public int PostingOrderDetailId { get; set; }
    public int EmployeeId { get; set; }
    public string DetailRemarks { get; set; }

    // ── NoteSheet remarks ───────────────────────────────────
    public string NoteSheetRemarks { get; set; }
    public string SendingRemark { get; set; }

    public string InterPostingRemark { get; set; }
    public string InterPostingRemarkType { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(30)]
    public string SendingRemarkType { get; set; }

    // ── Transfer unit ───────────────────────────────────────
    public int? TransferRabUnitId { get; set; }
    public string TransferRabUnitName { get; set; }
    public string TransferRabUnitNameBN { get; set; }

    // ── Employee info ───────────────────────────────────────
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

    // ── Districts ───────────────────────────────────────────
    public string PermanentDistrictName { get; set; }
    public string PermanentDistrictNameBN { get; set; }
    public string SpousePermanentDistrictName { get; set; }
    public string SpousePermanentDistrictNameBN { get; set; }

    // ── Mother org location (AOR) ───────────────────────────
    public string MotherOrgLocationName { get; set; }
    public string MotherOrgLocationNameBN { get; set; }

    // ── Previous mother org ─────────────────────────────────
    public string PreviousMotherOrgName { get; set; }
    public string PreviousMotherOrgNameBN { get; set; }

    // ── Previous RAB units ──────────────────────────────────
    public string PreviousRabUnits { get; set; }
    public string PreviousRabUnitsBN { get; set; }

    // ── Present RAB unit ────────────────────────────────────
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

    // ── Posting receive status ──────────────────────────────
    public string ReceiveStatus { get; set; }
}
