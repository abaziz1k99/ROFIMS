using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

/// <summary>
/// Repository for the dynamic employee report. Returns rows as property bags
/// (Dictionary&lt;string,object&gt;) keyed by ReportFieldRegistry field keys so
/// the wire shape matches whatever columns the caller asked for. Caller-side
/// access scope (allowedEmployeeIds, allowedMemberTypeIds, orgScopeRestricted)
/// is resolved by the handler and passed in — keeps the repo pure-data.
/// </summary>
public interface IDynamicReportQuery
{
    Task<DynamicEmployeeReportRepoResult> RunAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Per-employee counterpart to <see cref="RunAsync"/>. Reads from
    /// <c>vw_DynamicReportEmployeeBase</c> — no address join, so ONE ROW
    /// PER EMPLOYEE. Shared source for every employee-overview report
    /// (Member Appointment, Course, Education, etc.) so duplicates from
    /// the multi-address cardinality of the address view don't bleed
    /// into reports that don't need address rows.
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunEmployeeBaseAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Course-cardinality variant — one row per (employee × course).
    /// Reads from <c>vw_DynamicReportEmployeeCourse</c>. Backs the
    /// standalone Course report under the individual-reports page where
    /// the user searches by RAB ID / Service ID / NID / NID-Old and gets
    /// every course completed by the matching employee(s).
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunEmployeeCourseAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Education-cardinality variant — one row per (employee × education
    /// record). Reads from <c>vw_DynamicReportEmployeeEducation</c>.
    /// Backs the Individual Personnel → Education report.
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunEmployeeEducationAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Family-member-cardinality counterpart to <see cref="RunAsync"/>.
    /// Projects from <c>vw_DynamicReportFamilyMember</c> (one row per
    /// family member joined to the full employee record). Backs the
    /// family-occupation report's column picker so it can offer the same
    /// ~30 fields the employee report does, plus family-specific columns
    /// (familyMemberName, relation, occupation, occupationDetails, …).
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunFamilyAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deceased-cardinality variant — one row per deceased member. Reads from
    /// <c>vw_DynamicReportDeceased</c> (vw_DynamicReportEmployeeBase + the
    /// active 'Deceased' present-status filter + DateOfDeath / DeceasedReason /
    /// LastUnit columns) and resolves field definitions from
    /// <see cref="DeceasedReportFieldRegistry"/>. The deceased membership
    /// filter is baked into the view, and posting-status filtering is NOT
    /// applied (deceased members are rarely "Servings"). Backs the Death
    /// Member report's dynamic column picker.
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunDeceasedAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Long-stay-cardinality variant — one row per employee. Reads from
    /// <c>vw_DynamicReportLongStay</c> and resolves field definitions from
    /// <see cref="LongStayReportFieldRegistry"/>. Backs BOTH the "Stay over
    /// (N) Years" and "Stay After Reliever Joined" reports; their
    /// distinguishing filters are carried on the request
    /// (<c>RelieverJoinedOnly</c> / <c>MinStayValue</c> + <c>MinStayUnit</c>).
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunLongStayAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Near-home-cardinality variant — one row per employee. Reads from
    /// <c>vw_DynamicReportNearHome</c> and resolves field definitions from
    /// <see cref="NearHomeReportFieldRegistry"/>. Backs the "Members Posted Near
    /// Home / Wife District" report (#10): keeps only members whose currently-
    /// serving unit's AOR district list contains their own home district OR their
    /// wife's present district.
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunNearHomeAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Joining-leave variant — one row per (movement × member). Reads from
    /// <c>vw_DynamicReportJoiningLeave</c> and resolves field definitions from
    /// <see cref="JoiningLeaveReportFieldRegistry"/>. Backs the "Members on
    /// Joining Leave" report (#15): IsJoiningLeave movements exploded per member,
    /// defaulting to those currently on leave; the request's
    /// JoiningLeaveDateFrom / JoiningLeaveDateTo narrow the leave window.
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunJoiningLeaveAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movement variant — one row per (movement × member). Reads from
    /// <c>vw_DynamicReportMovement</c> and resolves field definitions from
    /// <see cref="MovementReportFieldRegistry"/>. Backs the "Members on
    /// Movement" report: every active movement exploded per member, defaulting
    /// to those NOT yet returned (currently on movement). The request's
    /// MovementType / MoveOrderType / MovementReasonId / DestinedRABUnitId /
    /// MovementReturnedFilter narrow the set, and MovementDateFrom /
    /// MovementDateTo bound the DateOfRelease window. Same scope semantics as
    /// the joining-leave report (org-tree + member-type).
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunMovementAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Leave variant — one row per APPROVED LeaveApplication. Reads from
    /// <c>vw_DynamicReportLeave</c> and resolves field definitions from
    /// <see cref="LeaveReportFieldRegistry"/>. Backs the "Members on Leave" report
    /// (leave-application / history): defaults to those currently on leave; the
    /// request's LeaveDateFrom / LeaveDateTo narrow the leave window. Same scope
    /// semantics as the joining-leave report (org-tree + member-type).
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunLeaveAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Punishment variant — one row per (employee × discipline record). Reads
    /// from <c>vw_DynamicReportPunishment</c> and resolves field definitions from
    /// <see cref="PunishmentReportFieldRegistry"/>. Backs the "Punishment Report"
    /// (#23). Member-type access scope is intentionally NOT applied; org-tree
    /// scope (allowedEmployeeIds) still is.
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunPunishmentAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Present-status variant — one row per member (latest PresentStatusInfo).
    /// Reads from <c>vw_DynamicReportPresentStatus</c> and resolves field
    /// definitions from <see cref="PresentStatusReportFieldRegistry"/>. Backs the
    /// overall present-status report; the request's <c>PresentStatusTypeFilter</c>
    /// selects the status (null/empty = all). Same scope semantics as the
    /// deceased report (org-tree + member-type).
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunPresentStatusAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Rank-wise variant — one row per employee. Reuses
    /// <c>vw_DynamicReportNearHome</c> (base + own/spouse home district +
    /// joining-in-present-unit date) with NO AOR match filter, and resolves field
    /// definitions from <see cref="RankWiseReportFieldRegistry"/>. The frontend
    /// requires a single Mother Org + Rank selection (passed as criteria).
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunRankWiseAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Unit-duration-cardinality variant — one row per posting stint. Reads
    /// from <c>vw_DynamicReportUnitDuration</c> and resolves field definitions
    /// from <see cref="UnitDurationReportFieldRegistry"/>. Requires
    /// <c>StintUnitId</c> on the request; optional overlap window via
    /// <c>StintOverlapFrom</c> / <c>StintOverlapTo</c>.
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunUnitDurationAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// RFTS-completion variant — one row per employee. Reads employee columns
    /// from <c>vw_DynamicReportEmployeeBase</c> and resolves fields from
    /// <see cref="RftsReportFieldRegistry"/>. The Completed/NotCompleted
    /// membership filter and the per-employee latest-RFTS-course columns are
    /// derived in C# from <c>RftsTraining</c> (scoped by the request's
    /// RftsCourseNo / RftsDateFrom / RftsDateTo). Access scope is member-type
    /// only (fail-open), preserving the legacy report's behavior.
    /// </summary>
    Task<DynamicEmployeeReportRepoResult> RunRftsAsync(
        DynamicReportRequest request,
        List<int> allowedMemberTypeIds,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Given an org-tree closure (set of CommonCode org node IDs the caller
    /// is allowed to see), returns the set of EmployeeIDs whose currently-
    /// active PreviousRABServiceInfo placement matches any of those nodes.
    /// Mirrors the resolution at the top of GetAddressLocationReportAsync.
    /// </summary>
    Task<List<int>> ResolveAllowedEmployeeIdsAsync(
        List<int> allowedOrgNodeIds,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deceased counterpart to <see cref="ResolveAllowedEmployeeIdsAsync"/>.
    /// Matches on each employee's MOST RECENT PreviousRABServiceInfo placement
    /// regardless of IsCurrentlyActive — a deceased member's placement is
    /// usually closed out, so the active-only resolver would wrongly exclude
    /// them from a scoped caller's view.
    /// </summary>
    Task<List<int>> ResolveAllowedDeceasedEmployeeIdsAsync(
        List<int> allowedOrgNodeIds,
        CancellationToken cancellationToken = default);
}

public class DynamicEmployeeReportRepoResult
{
    public List<Dictionary<string, object>> Items { get; set; } = new();
    public int TotalCount { get; set; }
    /// <summary>The set of columns that were projected, in caller order.</summary>
    public List<string> Columns { get; set; } = new();
    /// <summary>
    /// True when the SAME user-supplied criteria would match at least one
    /// row IF access-scope + member-type + posting-status filters were not
    /// applied. Lets the frontend distinguish "no permission" from "not
    /// found" without leaking out-of-scope row contents.
    /// </summary>
    public bool UnrestrictedHasMatches { get; set; }
}
