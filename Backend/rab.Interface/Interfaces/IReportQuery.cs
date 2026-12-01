using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface IReportQuery
{
    /// <summary>
    /// Lightweight: resolves ONLY the caller's access-scope snapshot (no data).
    /// The /employee-reports parent component calls this on init so it can lock
    /// its shared PostingStatus dropdown before any child report has fired.
    /// </summary>
    Task<ReportAccessibleScope> GetMyReportAccessScopeAsync(
        string? currentUserId,
        CancellationToken cancellationToken = default);


    /// <summary>
    /// Member/Appointment report scoped to the caller's accessible RAB-Unit org-tree
    /// closure and Member-Type allowlist (resolved from <paramref name="currentUserId"/>).
    /// When the org-tree allowlist is non-empty the query forces PostingStatus = Servings.
    /// </summary>
    Task<ScopedReportResult<MemberAppointmentReportRow>> GetMemberAppointmentReportAsync(
        MemberAppointmentReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<BatchCourseReportRow>> GetBatchCourseReportAsync(
        BatchCourseReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<EducationReportRow>> GetEducationReportAsync(
        EducationReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<GenericReportRow>> GetMotherOrgReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<GenericReportRow>> GetOfficerTypeReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<GenericReportRow>> GetCorpsReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<GenericReportRow>> GetTradeReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<GenericReportRow>> GetRabUnitReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<GenericReportRow>> GetWingsReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<BloodGroupReportRow>> GetBloodGroupReportAsync(
        BloodGroupReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<Dictionary<string, object>>> GetConfidentialRemarksReportAsync(
        ConfidentialRemarksReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<GenericReportRow>> GetPersonalQualificationReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<GenericReportRow>> GetProfessionalQualificationReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<GenericReportRow>> GetSpecialQualificationReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<GenericReportRow>> GetRabRankReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Family-member occupation report scoped to the caller's accessible
    /// RAB org-tree closure and member-type allowlist. Org-tree presence
    /// forces PostingStatus = Servings (same convention as
    /// <see cref="GetAddressLocationReportAsync"/>).
    /// </summary>
    Task<ScopedReportResult<FamilyOccupationReportRow>> GetFamilyOccupationReportAsync(
        FamilyOccupationReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Address-Location report scoped to the caller's accessible RAB-Unit org-tree
    /// closure and Member-Type allowlist. When the org-tree allowlist is non-empty,
    /// the query forces PostingStatus = Servings (only serving members carry a RAB
    /// placement to scope against) — the FE locks the filter accordingly.
    /// </summary>
    Task<AddressLocationReportResult> GetAddressLocationReportAsync(
        AddressLocationReportRequest request,
        List<int>? allowedOrgNodeIds,
        List<int>? rawSelectedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        CancellationToken cancellationToken = default);

    Task<ScopedReportResult<MemberTypeServingReportRow>> GetMemberTypeServingReportAsync(
        MemberTypeServingReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<PresentStatusByMotherOrgReportResponse> GetPresentStatusByMotherOrgReportAsync(
        PresentStatusByMotherOrgReportRequest request,
        CancellationToken cancellationToken = default);

    Task<PresentStatusUnitWiseReportResponse> GetPresentStatusUnitWiseReportAsync(
        PresentStatusUnitWiseReportRequest request,
        CancellationToken cancellationToken = default);

}
