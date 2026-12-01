using System.Collections.Generic;

namespace ViewModels;

/// <summary>
/// Caller's accessible-scope snapshot, attached to scope-aware report responses
/// so the UI can:
///  - Render the unit / member-type chip under the report title.
///  - Lock the PostingStatus filter to "Servings" when the org scope is
///    restricted (other statuses have no RAB placement to scope against).
///
/// Every field is nullable to keep the JSON payload tiny when nothing is
/// restricted — clients treat null / empty as "unrestricted on that axis".
/// </summary>
public class ReportAccessibleScope
{
    public bool OrganizationScopeRestricted { get; set; }
    public List<string>? OrganizationNames { get; set; }
    public List<string>? OrganizationNamesBN { get; set; }
    /// <summary>Names (EN) of the RAB Units the caller is restricted to. Null = unrestricted.</summary>
    public List<string>? RabUnitNames { get; set; }
    /// <summary>Bangla pair of <see cref="RabUnitNames"/>.</summary>
    public List<string>? RabUnitNamesBN { get; set; }
    /// <summary>Names (EN) of the Member Types the caller is restricted to. Null = unrestricted.</summary>
    public List<string>? MemberTypeNames { get; set; }
    /// <summary>Bangla pair of <see cref="MemberTypeNames"/>.</summary>
    public List<string>? MemberTypeNamesBN { get; set; }
    /// <summary>
    /// True when the caller has org-tree restrictions configured — the FE locks
    /// PostingStatus to "Servings" and the backend hard-overrides any other status
    /// the client tried to pass.
    /// </summary>
    public bool OrgScopeRestricted { get; set; }
}

/// <summary>
/// Generic scoped-report wrapper used by every report endpoint under
/// employee-reports. Replaces the legacy <c>(List&lt;T&gt;, int)</c> tuples so a
/// single shape carries data + the scope chip metadata.
/// </summary>
public class ScopedReportResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public ReportAccessibleScope Scope { get; set; } = new();
}

/// <summary>Request for Member/Appointment report. Pagination is required.</summary>
public class MemberAppointmentReportRequest
{
    public int? OrgId { get; set; }
    public int? RankId { get; set; }
    public int? TradeId { get; set; }
    public string JoiningDateFrom { get; set; }
    public string JoiningDateTo { get; set; }
    /// <summary>PostingStatus filter: "Servings", "ExMember", "Supernumerary", "Pending", or null/empty for all.</summary>
    public string PostingStatus { get; set; }
    /// <summary>
    /// Optional AppointmentCategory CommonCode CodeId — the parent
    /// employee-reports dropdown sends this. Filters by
    /// <c>EmployeeInfo.Appointment</c>; the report view doesn't expose
    /// the field directly, so the query joins via a subquery.
    /// </summary>
    public int? CommonCodeId { get; set; }
    public ReportPaginationRequest Pagination { get; set; }
}

/// <summary>Request for Batch/Course report.</summary>
public class BatchCourseReportRequest
{
    public int? OrgId { get; set; }
    public int? RankId { get; set; }
    public int? TradeId { get; set; }
    public int? CourseBatchId { get; set; }
    /// <summary>PostingStatus filter: "Servings", "ExMember", "Supernumerary", "Pending", or null/empty for all.</summary>
    public string PostingStatus { get; set; }
    public ReportPaginationRequest Pagination { get; set; }
}

/// <summary>Request for Education report.</summary>
public class EducationReportRequest
{
    public int? OrgId { get; set; }
    public int? RankId { get; set; }
    public int? TradeId { get; set; }
    public int? QualificationId { get; set; }
    public int? SubjectId { get; set; }
    /// <summary>PostingStatus filter: "Servings", "ExMember", "Supernumerary", "Pending", or null/empty for all.</summary>
    public string PostingStatus { get; set; }
    public ReportPaginationRequest Pagination { get; set; }
}

public class ReportPaginationRequest
{
    public int page_no { get; set; } = 1;
    public int row_per_page { get; set; } = 20;
}

/// <summary>One row for Member/Appointment report (API response).</summary>
public class MemberAppointmentReportRow
{
    public int Ser { get; set; }
    public string OrgName { get; set; }
    public string OrgNameBN { get; set; }
    public string ServiceId { get; set; }
    public string Rank { get; set; }
    public string RankBN { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public string Name { get; set; }
    public string NameBN { get; set; }
    public string PresentUnit { get; set; }
    public string PresentUnitBN { get; set; }
    public string JoiningDate { get; set; }
    public string Rmks { get; set; }
}

/// <summary>One row for Batch/Course report.</summary>
public class BatchCourseReportRow
{
    public int Ser { get; set; }
    public string OrgName { get; set; }
    public string OrgNameBN { get; set; }
    public string ServiceId { get; set; }
    public string Rank { get; set; }
    public string RankBN { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public string Name { get; set; }
    public string NameBN { get; set; }
    public string PresentUnit { get; set; }
    public string PresentUnitBN { get; set; }
    public string CourseBatch { get; set; }
    public string CourseBatchBN { get; set; }
    public string Rmks { get; set; }
}

/// <summary>One row for Education report.</summary>
public class EducationReportRow
{
    public int Ser { get; set; }
    public string OrgName { get; set; }
    public string OrgNameBN { get; set; }
    public string ServiceId { get; set; }
    public string Rank { get; set; }
    public string RankBN { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public string Name { get; set; }
    public string NameBN { get; set; }
    public string PresentUnit { get; set; }
    public string PresentUnitBN { get; set; }
    public string HigherEducationQualification { get; set; }
    public string HigherEducationQualificationBN { get; set; }
    public string Subject { get; set; }
    public string SubjectBN { get; set; }
}

/// <summary>Request for Mother Org / Officer Type / RAB Unit / Wings reports. Pagination is required. CommonCodeId = selected dropdown value. MotherUnitId = optional unit filter (Mother Org report only).</summary>
public class GenericReportRequest
{
    public int? OrgId { get; set; }
    public int? RankId { get; set; }
    public int? TradeId { get; set; }
    public int? CommonCodeId { get; set; }
    /// <summary>
    /// Optional multi-value filter. When non-null and non-empty, the report filters on FilterCodeId IN (CommonCodeIds)
    /// and takes precedence over <see cref="CommonCodeId"/>. Used by the Corps and Trade reports where multiple
    /// CommonCode rows may share the same display label ("N/A") and the dropdown collapses them into a single option.
    /// </summary>
    public List<int> CommonCodeIds { get; set; }
    /// <summary>Mother Org Unit (child org) for Mother Org report filter.</summary>
    public int? MotherUnitId { get; set; }
    /// <summary>PostingStatus filter: "Servings", "ExMember", "Supernumerary", "Pending", or null/empty for all.</summary>
    public string PostingStatus { get; set; }
    public ReportPaginationRequest Pagination { get; set; }
}

/// <summary>One row for Mother Org, Officer Type, RAB Unit, Wings reports (same shape).</summary>
public class GenericReportRow
{
    public int Ser { get; set; }
    public string OrgName { get; set; }
    public string OrgNameBN { get; set; }
    public string ServiceId { get; set; }
    public string Rank { get; set; }
    public string RankBN { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public string Name { get; set; }
    public string NameBN { get; set; }
    public string PresentUnit { get; set; }
    public string PresentUnitBN { get; set; }
    public string Rmks { get; set; }
}

/// <summary>
/// Request for Blood Group report. PersonalInfo.BloodGroup is a free-text column (e.g. "A+",
/// "O-"), so the filter is a string rather than a CommonCode CodeId.
/// </summary>
public class BloodGroupReportRequest
{
    public int? OrgId { get; set; }
    public int? RankId { get; set; }
    public int? TradeId { get; set; }
    /// <summary>Blood group label (e.g. "A+"). Empty/null = no filter.</summary>
    public string BloodGroup { get; set; }
    /// <summary>PostingStatus filter: "Servings", "ExMember", "Supernumerary", "Pending", or null/empty for all.</summary>
    public string PostingStatus { get; set; }
    public ReportPaginationRequest Pagination { get; set; }
}

/// <summary>One row for the Blood Group report.</summary>
public class BloodGroupReportRow
{
    public int Ser { get; set; }
    public string OrgName { get; set; }
    public string OrgNameBN { get; set; }
    public string ServiceId { get; set; }
    public string Rank { get; set; }
    public string RankBN { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public string Name { get; set; }
    public string NameBN { get; set; }
    public string PresentUnit { get; set; }
    public string PresentUnitBN { get; set; }
    public string BloodGroup { get; set; }
    public string Rmks { get; set; }
}

/// <summary>
/// Request for Confidential Remarks report. Only members with at least one
/// confidential remark (AdditionalRemarksInfo.IsConfidential) are returned.
/// Optional RemarksSearchText applies a Contains filter on remark text.
/// </summary>
public class ConfidentialRemarksReportRequest
{
    public List<int> OrgIds { get; set; }
    public List<int> MemberTypeIds { get; set; }
    public List<int> RankIds { get; set; }
    /// <summary>
    /// EquivalentName CodeIds (universal RAB rank tiers). Matched via
    /// RankEquivalent — an employee qualifies when their ArmyRank maps to any
    /// of the picked tiers, regardless of mother organization.
    /// </summary>
    public List<int> RabRankIds { get; set; }
    public List<int> CorpsIds { get; set; }
    public List<int> TradeIds { get; set; }
    public List<int> RabOrgNodeIds { get; set; }
    /// <summary>Optional Contains filter on confidential remark text.</summary>
    public string RemarksSearchText { get; set; }
    /// <summary>Optional Contains filter matching Service ID or RAB ID.</summary>
    public string IdSearchText { get; set; }
    public string PostingStatus { get; set; }
    /// <summary>Registry field keys to project from vw_DynamicReportEmployeeBase.</summary>
    public List<string> Columns { get; set; }
    public ReportPaginationRequest Pagination { get; set; }
}

/// <summary>One row for the Confidential Remarks report.</summary>
public class ConfidentialRemarksReportRow
{
    public int Ser { get; set; }
    public string OrgName { get; set; }
    public string OrgNameBN { get; set; }
    public string ServiceId { get; set; }
    public string Rank { get; set; }
    public string RankBN { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public string Name { get; set; }
    public string NameBN { get; set; }
    public string PresentUnit { get; set; }
    public string PresentUnitBN { get; set; }
    /// <summary>Same as PresentUnit — matches dynamic-report <c>rabUnit</c> field key.</summary>
    public string RabUnit { get; set; }
    public string RabUnitBN { get; set; }
    public string ConfidentialRemarks { get; set; }
    public string Rmks { get; set; }
}

/// <summary>Request for Family Member Occupation report. Pagination is required.</summary>
public class FamilyOccupationReportRequest
{
    /// <summary>Relation type filter (CommonCode CodeId for Relation type, e.g. Spouse).</summary>
    public int? RelationId { get; set; }
    /// <summary>Occupation filter (CommonCode CodeId for Occupation type).</summary>
    public int? OccupationId { get; set; }
    /// <summary>PostingStatus filter: "Servings", "ExMember", "Supernumerary", or null/empty for all.</summary>
    public string PostingStatus { get; set; }
    /// <summary>Filter by RAB ID (exact match).</summary>
    public string RabId { get; set; }
    /// <summary>Filter by Service ID (exact match).</summary>
    public string ServiceId { get; set; }
    /// <summary>Filter by NID (exact match).</summary>
    public string Nid { get; set; }
    public ReportPaginationRequest Pagination { get; set; }
}

/// <summary>One row for Family Member Occupation report.</summary>
public class FamilyOccupationReportRow
{
    public int Ser { get; set; }
    public string FamilyMemberName { get; set; }
    public string FamilyMemberNameBN { get; set; }
    /// <summary>Relation type label (e.g. "Father", "Mother"), resolved from CommonCode of CodeType "Relationship".</summary>
    public string Relation { get; set; }
    public string RelationBN { get; set; }
    public string Occupation { get; set; }
    public string OccupationBN { get; set; }
    public string OccupationDetails { get; set; }
    public string Name { get; set; }
    public string NameBN { get; set; }
    public string RABID { get; set; }
    public string ServiceId { get; set; }
    public string Rank { get; set; }
    public string RankBN { get; set; }
    public string OrgName { get; set; }
    public string OrgNameBN { get; set; }
}

/// <summary>Request for Address Location (Division/District/Upazila/Post Office) report. Pagination is required.</summary>
public class AddressLocationReportRequest
{
    /// <summary>Division filter (CommonCode CodeId for Division).</summary>
    public int? DivisionId { get; set; }
    /// <summary>District filter (CommonCode CodeId for District).</summary>
    public int? DistrictId { get; set; }
    /// <summary>Upazila filter (CommonCode CodeId for Upazila/Thana).</summary>
    public int? UpazilaId { get; set; }
    /// <summary>Post Office filter (CommonCode CodeId for PostOffice).</summary>
    public int? PostOfficeId { get; set; }
    /// <summary>PostingStatus filter: "Servings", "ExMember", "Supernumerary" (includes Pending/PendingForJoining), or null/empty for all.</summary>
    public string PostingStatus { get; set; }
    /// <summary>Filter by RAB ID (exact match).</summary>
    public string RabId { get; set; }
    /// <summary>Filter by Service ID (exact match).</summary>
    public string ServiceId { get; set; }
    /// <summary>Filter by NID (exact match).</summary>
    public string Nid { get; set; }
    /// <summary>True = only Active addresses; false/null = all addresses (including history).</summary>
    public bool? ActiveOnly { get; set; }
    /// <summary>LocationType filter: "Permanent", "Present", "SpousePermanent", "SpousePresent", or null/empty for all.</summary>
    public string LocationType { get; set; }
    /// <summary>Address owner filter: "Self" = FMID is null/0 (employee own), or a Relationship CommonCode CodeId (e.g. Wife=123). Null/empty = all.</summary>
    public string AddressOwner { get; set; }
    public ReportPaginationRequest Pagination { get; set; }
}

/// <summary>One row for Address Location report.</summary>
public class AddressLocationReportRow
{
    public int Ser { get; set; }
    public string OrgName { get; set; }
    public string OrgNameBN { get; set; }
    public string ServiceId { get; set; }
    public string RABID { get; set; }
    public string Rank { get; set; }
    public string RankBN { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public string Name { get; set; }
    public string NameBN { get; set; }
    public string RABUnit { get; set; }
    public string RABUnitBN { get; set; }
    public string LocationType { get; set; }
    public string AddressOwner { get; set; }
    public string AddressOwnerBN { get; set; }
    public string Division { get; set; }
    public string DivisionBN { get; set; }
    public string District { get; set; }
    public string DistrictBN { get; set; }
    public string Upazila { get; set; }
    public string UpazilaBN { get; set; }
    public string PostOffice { get; set; }
    public string PostOfficeBN { get; set; }
    public string Address { get; set; }
    public string AddressBN { get; set; }
    /// <summary>
    /// Member status code (EmployeeInfo.PostingStatus): "Servings", "ExMember",
    /// "Supernumerary", "Pending", "PendingForJoining". Frontend maps the code
    /// to a localized label. Populated for every row; only rendered as a column
    /// on the report when the user picks "All" in the Member Status filter.
    /// </summary>
    public string Status { get; set; }
    public string Rmks { get; set; }
}

/// <summary>
/// Wrapper return for the AddressLocation report. Kept as a thin subclass so
/// existing wire-up keeps compiling; new code should use
/// <see cref="ScopedReportResult{T}"/> directly. Exposes flat properties on
/// the legacy controller wrapper for backwards compatibility.
/// </summary>
public class AddressLocationReportResult : ScopedReportResult<AddressLocationReportRow>
{
    // Convenience flattened accessors so the controller's JSON wrapper can
    // serialise this shape without restructuring (existing wire format on
    // /GetAddressLocationReport's accessibleScope hasn't changed).
    public List<string>? AccessibleRabUnitNames
    {
        get => Scope.RabUnitNames;
        set => Scope.RabUnitNames = value;
    }
    public List<string>? AccessibleRabUnitNamesBN
    {
        get => Scope.RabUnitNamesBN;
        set => Scope.RabUnitNamesBN = value;
    }
    public List<string>? AccessibleMemberTypeNames
    {
        get => Scope.MemberTypeNames;
        set => Scope.MemberTypeNames = value;
    }
    public List<string>? AccessibleMemberTypeNamesBN
    {
        get => Scope.MemberTypeNamesBN;
        set => Scope.MemberTypeNamesBN = value;
    }
    public bool OrgScopeRestricted
    {
        get => Scope.OrgScopeRestricted;
        set => Scope.OrgScopeRestricted = value;
    }
}

/// <summary>
/// Request for the combined Member Type Serving report. Cascaded filter: MemberTypeId -> RabUnitId -> RabWingId.
/// Joining-in-RAB and Service-History date ranges are inclusive ISO dates ("yyyy-MM-dd"). Pagination is required.
/// </summary>
public class MemberTypeServingReportRequest
{
    /// <summary>EmployeeType CommonCode CodeId.</summary>
    public int? MemberTypeId { get; set; }
    /// <summary>RAB Unit CommonCode CodeId.</summary>
    public int? RabUnitId { get; set; }
    /// <summary>RAB Wing CommonCode CodeId (typically child of selected RAB Unit).</summary>
    public int? RabWingId { get; set; }
    public int? OrgId { get; set; }
    public int? RankId { get; set; }
    /// <summary>Inclusive lower bound for EmployeeInfo.JoiningDate.</summary>
    public string JoiningInRabFrom { get; set; }
    /// <summary>Inclusive upper bound for EmployeeInfo.JoiningDate.</summary>
    public string JoiningInRabTo { get; set; }
    /// <summary>Inclusive lower bound for current PreviousRABServiceInfo.ServiceFrom.</summary>
    public string ServiceHistoryFrom { get; set; }
    /// <summary>Inclusive upper bound for current PreviousRABServiceInfo.ServiceFrom.</summary>
    public string ServiceHistoryTo { get; set; }
    /// <summary>PostingStatus filter; defaults server-side to "Servings" when null/empty.</summary>
    public string PostingStatus { get; set; }
    public ReportPaginationRequest Pagination { get; set; }
}

/// <summary>One row for the combined Member Type Serving report.</summary>
public class MemberTypeServingReportRow
{
    public int Ser { get; set; }
    public string OrgName { get; set; }
    public string OrgNameBN { get; set; }
    public string ServiceId { get; set; }
    public string Rank { get; set; }
    public string RankBN { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public string Name { get; set; }
    public string NameBN { get; set; }
    public string PresentUnit { get; set; }
    public string PresentUnitBN { get; set; }
    public string JoiningInRab { get; set; }
    public string DateOfJoinInPresentUnit { get; set; }
    public string Rmks { get; set; }
}

/// <summary>Request for the Present Status by Mother Org monthly pivot report.</summary>
public class PresentStatusByMotherOrgReportRequest
{
    /// <summary>Start of date range (inclusive). ISO format "yyyy-MM-dd".</summary>
    public string FromDate { get; set; }
    /// <summary>End of date range (inclusive). ISO format "yyyy-MM-dd".</summary>
    public string ToDate { get; set; }
    /// <summary>PostingStatus filter: "Servings", "ExMember", "Supernumerary", or null/empty for all.</summary>
    public string PostingStatus { get; set; }
    /// <summary>PresentStatusType filter: "OnDuty", "Absent", etc., or null/empty for all.</summary>
    public string PresentStatusType { get; set; }
}

/// <summary>One dynamic column (a mother organization) in the pivot report.</summary>
public class PresentStatusMotherOrgColumn
{
    public int OrgId { get; set; }
    public string OrgNameEN { get; set; }
    public string OrgNameBN { get; set; }
}

/// <summary>One row (a month) in the Present Status × Mother Org monthly pivot report.</summary>
public class PresentStatusByMotherOrgRow
{
    public int MonthNumber { get; set; }
    public int Year { get; set; }
    public string MonthLabelEN { get; set; }
    public string MonthLabelBN { get; set; }
    /// <summary>Counts keyed by OrgId. Missing key = 0.</summary>
    public Dictionary<int, int> Counts { get; set; } = new();
    public int Total { get; set; }
}

/// <summary>Full response for the Present Status by Mother Org monthly pivot report.</summary>
public class PresentStatusByMotherOrgReportResponse
{
    public List<PresentStatusMotherOrgColumn> Columns { get; set; } = new();
    public List<PresentStatusByMotherOrgRow> Rows { get; set; } = new();
    public Dictionary<int, int> ColumnTotals { get; set; } = new();
    public int GrandTotal { get; set; }
}

// ── Present Status Unit Wise monthly pivot report ───────────────────────

/// <summary>Request for Present Status Unit Wise report. RTU filter is hardcoded.</summary>
public class PresentStatusUnitWiseReportRequest
{
    /// <summary>Start of date range (inclusive). ISO "yyyy-MM-dd".</summary>
    public string FromDate { get; set; }
    /// <summary>End of date range (inclusive). ISO "yyyy-MM-dd".</summary>
    public string ToDate { get; set; }
    /// <summary>PostingStatus filter: "Servings", "ExMember", "Supernumerary", or null/empty for all.</summary>
    public string PostingStatus { get; set; }
    /// <summary>PresentStatusType filter (e.g. "RTUOnDisciplineIssue"), or null/empty for all.</summary>
    public string PresentStatusType { get; set; }
    /// <summary>CommonCode.CodeId (CodeType='RabUnit') to filter to a single battalion, or null for all units.</summary>
    public int? RabUnitId { get; set; }
}

/// <summary>One dynamic column (a month) in the Present Status Unit Wise pivot report.</summary>
public class PresentStatusUnitWiseMonthColumn
{
    public int MonthNumber { get; set; }
    public int Year { get; set; }
    public string LabelEN { get; set; }
    public string LabelBN { get; set; }
}

/// <summary>One row (a wing/battalion) in the Present Status Unit Wise report.</summary>
public class PresentStatusUnitWiseRow
{
    public int UnitId { get; set; }
    public string UnitNameEN { get; set; }
    public string UnitNameBN { get; set; }
    public string UnitType { get; set; }
    /// <summary>Counts keyed by MonthNumber. Missing key = 0.</summary>
    public Dictionary<int, int> Counts { get; set; } = new();
    public int Total { get; set; }
}

/// <summary>Full response for Present Status Unit Wise report.</summary>
public class PresentStatusUnitWiseReportResponse
{
    public List<PresentStatusUnitWiseMonthColumn> MonthColumns { get; set; } = new();
    public List<PresentStatusUnitWiseRow> Rows { get; set; } = new();
    public Dictionary<int, int> MonthTotals { get; set; } = new();
    public int GrandTotal { get; set; }
}
