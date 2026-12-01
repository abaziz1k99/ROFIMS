namespace ViewModels;

/// <summary>
/// Minimal projection of an employee's RAB-org placement + member-type used for
/// access-scope checks (org-tree closure + member-type allowlist). Returned by
/// <c>IEmployeeServiceOverviewQuery.GetEmployeeAccessPlacementAsync</c>.
///
/// Carries every hierarchy level (Unit / Wing / Branch / Sub-Branch / Section /
/// Sub-Section + the deepest OrganogramPlacementCodeId) so the access check can
/// match the caller's accessible-node closure with an OR-chain over whichever
/// level(s) are populated on the employee record.
/// </summary>
public class EmployeeAccessPlacementDto
{
    public int EmployeeID { get; set; }
    public int? MemberTypeId { get; set; }
    public int? RABUnitId { get; set; }
    public int? RABWingCodeId { get; set; }
    public int? RABBranchCodeId { get; set; }
    public int? RABSubBranchCodeId { get; set; }
    public int? RABSectionCodeId { get; set; }
    public int? RABSubSectionCodeId { get; set; }
    public int? OrganogramPlacementCodeId { get; set; }
}
