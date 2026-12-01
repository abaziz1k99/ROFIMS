#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_DynamicReportEmployeeBase. Per-employee
/// counterpart to <see cref="DynamicReportEmployeeView"/> — same columns
/// minus the address fields, so ONE ROW PER EMPLOYEE (no row-multiplication
/// from the AddressInfo left join).
///
/// Shared source for every employee-overview report (Member Appointment,
/// Course, Education, etc.). Don't add joins here that would multiply
/// row count — they belong on a separate view.
/// </summary>
[Table("vw_DynamicReportEmployeeBase")]
public class DynamicReportEmployeeBaseView
{
    [Key]
    public int EmployeeID { get; set; }

    public string ServiceId { get; set; }
    public string RABID { get; set; }
    public string NameEnglish { get; set; }
    public string NameBangla { get; set; }
    public string NID { get; set; }
    /// <summary>Pre-Smart NID number — older PersonalInfo.NidOld column.
    /// Lives alongside NID so a single search input can match either.</summary>
    public string NIDOld { get; set; }

    public int? PrefixId { get; set; }
    public string Prefix { get; set; }
    public string PrefixBN { get; set; }

    public int? AppointmentId { get; set; }
    public string Appointment { get; set; }
    public string AppointmentBN { get; set; }

    public int? MemberTypeId { get; set; }
    public string MemberType { get; set; }
    public string MemberTypeBN { get; set; }

    public int? MotherOrganizationId { get; set; }
    public string MotherOrganization { get; set; }
    public string MotherOrganizationBN { get; set; }

    public int? ArmyRankId { get; set; }
    public string ArmyRank { get; set; }
    public string ArmyRankBN { get; set; }

    public int? CorpsId { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }

    public int? TradeId { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public string TradeRemarks { get; set; }

    public int? GenderId { get; set; }
    public string Gender { get; set; }
    public string GenderBN { get; set; }

    public DateOnly? DateOfCommission { get; set; }
    public DateOnly? DateOfJoiningInServiceTraining { get; set; }

    public int? MotherUnitId { get; set; }
    public string MotherUnit { get; set; }
    public string MotherUnitBN { get; set; }
    public string Location { get; set; }

    public int? RABUnitId { get; set; }
    public string RABUnit { get; set; }
    public string RABUnitBN { get; set; }
    public DateOnly? RABServiceFrom { get; set; }
    public DateOnly? RABServiceTo { get; set; }

    public bool? Status { get; set; }
    public string PostingStatus { get; set; }
    public DateOnly? JoiningDate { get; set; }

    public int? PermanentDistrictType { get; set; }
    public string PermanentDistrictTypeName { get; set; }

    public DateOnly? DOB { get; set; }
    public int? ReligionId { get; set; }
    public string ReligionName { get; set; }
    public string BloodGroup { get; set; }
    public int? MaritalStatusId { get; set; }
    public string MaritalStatusName { get; set; }
    public string MobileNo { get; set; }
    public string Email { get; set; }

    public int? OfficerTypeId { get; set; }
    public string OfficerType { get; set; }
    public string OfficerTypeBN { get; set; }

    public int? RABWingId { get; set; }
    public string RABWing { get; set; }
    public string RABWingBN { get; set; }

    // Deeper org-tree placement levels — queryable ids for the cascading
    // org-tree filter (rabOrgNode). Projection-only otherwise.
    public int? RABBranchId { get; set; }
    public int? RABSubBranchId { get; set; }
    public int? RABSectionId { get; set; }
    public int? RABSubSectionId { get; set; }

    /// <summary>Full org-tree placement: Battalion &gt; Wing &gt; Branch &gt; Sub-Branch &gt; Section &gt; Sub-Section (NULL levels skipped).</summary>
    public string RABUnitHierarchy { get; set; }
    public string RABUnitHierarchyBN { get; set; }

    /// <summary>RAB-equivalent rank (MotherOrgRank → RankEquivalent → EquivalentName).</summary>
    /// <remarks>
    /// RabRankId is the EquivalentName CommonCode id. Its SortOrder is the single
    /// cross-org RAB seniority ladder — the only rank scale comparable between
    /// mother orgs — so Nominal Roll "Rank Seniority" orders on it.
    /// </remarks>
    public int? RabRankId { get; set; }
    public string RabRank { get; set; }
    public string RabRankBN { get; set; }

    // ...Id columns now carry a comma-separated CommonCode id CSV (multi-select);
    // the unsuffixed columns carry the comma-joined labels.
    public string PersonalQualificationId { get; set; }
    public string PersonalQualification { get; set; }
    public string PersonalQualificationBN { get; set; }

    public string ProfessionalQualificationId { get; set; }
    public string ProfessionalQualification { get; set; }
    public string ProfessionalQualificationBN { get; set; }

    /// <summary>Gallantry Awards / Decorations — comma-joined CommonCode labels.</summary>
    public string Awards { get; set; }
    public string AwardsBN { get; set; }

    /// <summary>Raw CSV of Decoration CommonCode CodeIds (e.g. "12,45,78"). The
    /// `decorationMatch` filter sentinel uses LIKE '%,X,%' membership against the
    /// padded value — no column projection (mirrors <see cref="SpecialQualifications"/>).</summary>
    public string AwardsCodeIds { get; set; }

    /// <summary>CSV of CommonCode CodeIds (e.g. "12,45,78"). The
    /// `specialQualificationMatch` filter sentinel uses LIKE '%,X,%'
    /// membership against the padded value — no column projection.</summary>
    public string SpecialQualifications { get; set; }
}
