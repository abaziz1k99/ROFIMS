using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the dynamic employee report. <c>CurrentUserId</c> is
/// populated from the auth context by the controller and consumed by the
/// handler to resolve access scope (org-tree closure → allowed employee IDs;
/// member-type allowlist) — same recipe the address-location report uses.
/// </summary>
public record GetDynamicEmployeeReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;

/// <summary>
/// Result for the dynamic employee report. Returns raw scope IDs (not
/// resolved names) — the frontend already has a CommonCode lookup service
/// and can resolve display labels client-side. Skipping in-repo name
/// resolution shaves one round-trip per call.
/// </summary>
public class DynamicEmployeeReportResult
{
    public List<Dictionary<string, object>> Items { get; set; } = new();
    public int TotalCount { get; set; }
    /// <summary>Column field-keys actually returned, in caller order.</summary>
    public List<string> Columns { get; set; } = new();

    /// <summary>RAB Unit CommonCode IDs the caller is restricted to. Empty
    /// list = unrestricted on this axis. Frontend looks up names client-side.</summary>
    public List<int> AccessibleRabUnitIds { get; set; } = new();
    /// <summary>Member-type (EmployeeType) CommonCode IDs the caller is
    /// restricted to. Empty list = unrestricted.</summary>
    public List<int> AccessibleMemberTypeIds { get; set; } = new();
    /// <summary>True when the caller has org-tree restrictions configured.
    /// Mirrors AddressLocationReportResult.OrgScopeRestricted.</summary>
    public bool OrgScopeRestricted { get; set; }

    /// <summary>
    /// True when the user-supplied criteria would match at least one row
    /// IF access filters were not applied. Lets the frontend distinguish
    /// "no permission" from "not found" on a filtered-empty result.
    /// </summary>
    public bool UnrestrictedHasMatches { get; set; }
}
