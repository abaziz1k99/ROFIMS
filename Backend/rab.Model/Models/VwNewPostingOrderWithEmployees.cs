#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("vw_NewPostingOrderWithEmployees")]
public class VwNewPostingOrderWithEmployees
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

    // ── Approval ────────────────────────────────────────────
    public int? ApprovalEmployeeId { get; set; }
    public string ApprovalStatus { get; set; }
    public string ApprovalNote { get; set; }
    public string CancelReason { get; set; }
    public DateTimeOffset? ApprovalDate { get; set; }

    // ── NoteSheet ───────────────────────────────────────────
    public string NoteSheetNo { get; set; }
    public int? NsTextType { get; set; }
    public int? DraftPostingMasterId { get; set; }

    // ── Detail ──────────────────────────────────────────────
    public int PostingOrderDetailId { get; set; }
    public int EmployeeId { get; set; }

    [NotMapped]
    public string ApprovedPreviousWorkplace { get; set; }
    [NotMapped]
    public string ApprovedPreviousWorkplaceBN { get; set; }
    public string DetailRemarks { get; set; }

    // ── NoteSheet remarks ───────────────────────────────────
    public string NoteSheetRemarks { get; set; }
    public string SendingRemark { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(30)]
    public string SendingRemarkType { get; set; }
    public string InterPostingRemark { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(30)]
    public string InterPostingRemarkType { get; set; }

    // ── Transfer unit ───────────────────────────────────────
    public int? TransferRabUnitId { get; set; }
    public string TransferRabUnitName { get; set; }
    public string TransferRabUnitNameBN { get; set; }
    public bool? TransferIsHq { get; set; }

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
    // Corps code (EmployeeInfo.Branch) + employee's top-level Mother Org — for
    // resolving the Corps Office scoped to the employee's own mother organization.
    public int? CorpsId { get; set; }
    public int? MotherOrgId { get; set; }
    // Employee's Member Type (EmployeeType CommonCode) — Corps Office অনুলিপি gates on this first.
    public int? MemberTypeId { get; set; }
    public string TradeName { get; set; }
    public string TradeNameBN { get; set; }
    public string TradeRemarks { get; set; }
    public string ProfessionalQualification { get; set; }
    public string ProfessionalQualificationBN { get; set; }
    public string GallantryAwardsDecoration { get; set; }
    public string GallantryAwardsDecorationBN { get; set; }
    // পদবি বিবরণ — EmployeeInfo.SpecialQualifications CSV resolved to CommonCode names.
    public string SpecialQualifications { get; set; }
    public string SpecialQualificationsBN { get; set; }
    public string MotherUnitName { get; set; }
    public string MotherUnitNameBN { get; set; }
    // Mother unit district (EmployeeInfo.LastMotherUnitDistrictId, MotherOrg fallback)
    public string MotherUnitDistrictName { get; set; }
    public string MotherUnitDistrictNameBN { get; set; }
    public DateOnly? JoiningDateInRAB { get; set; }
    public int? RankSortOrder { get; set; }
    // Root organisation order (parent of the leaf posting unit) — the view now resolves
    // this to mo_root so posting-order sorting groups members of the same mother org
    // (e.g. Police) together, then by service id. See GetPostingOrderEmployeesAsync.
    public int? MotherOrgSortOrder { get; set; }
    // RAB-equivalent rank seniority (Basic Setup → Rank Equivalent). Posting orders
    // (inter and new) sort by this first, then RankSortOrder — see GetPostingOrderEmployeesAsync.
    public int? RabRankSortOrder { get; set; }

    // ── Present RAB unit hierarchy (current serving posting) — পূর্ববতী কর্মস্থল on interposting ──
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

    // পূর্ববতী কর্মস্থল অংশ ২: '/'-joined chain of the member's RAB postings
    // (deepest node each), oldest→present, from PreviousRABServiceInfo.
    public string PrevRabServiceChain { get; set; }
    public string PrevRabServiceChainBN { get; set; }

    // ── District ────────────────────────────────────────────
    public string PermanentDistrictName { get; set; }
    public string PermanentDistrictNameBN { get; set; }

    // ── Posting receive status ──────────────────────────────
    public string ReceiveStatus { get; set; }
}
