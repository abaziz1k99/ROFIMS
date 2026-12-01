using System;
using System.Collections.Generic;

namespace ViewModels;

/// <summary>
/// Request shape for the dynamic employee report. Reuses
/// <see cref="DynamicSearchCriterion"/> for filter clauses (same field-key +
/// per-type value envelopes the existing dynamic-search engine already
/// understands), and adds <c>Columns</c> for projection and <c>Sort</c> for
/// per-call ordering overrides.
/// </summary>
public class DynamicReportRequest
{
    /// <summary>
    /// Field keys (matching <see cref="ReportFieldRegistry"/>) that should
    /// appear in the response. Composite columns (<c>personnel</c>,
    /// <c>address</c>) auto-expand to their underlying atomic fields
    /// server-side, so the client doesn't need to list them. An empty
    /// list defaults to <c>ReportFieldRegistry.GetDefaultVisible()</c>.
    /// </summary>
    public List<string> Columns { get; set; } = new();

    /// <summary>Filter clauses — same envelope as dynamic-search.</summary>
    public List<DynamicSearchCriterion> Criteria { get; set; } = new();

    /// <summary>
    /// Toolbar quick-search: Contains match against Service ID OR RAB ID.
    /// Null/empty disables the filter.
    /// </summary>
    public string IdSearchText { get; set; }

    /// <summary>
    /// Override the default sort order (MotherOrg → Rank → Corps → Trade →
    /// ServiceId). Field keys must exist in <see cref="ReportFieldRegistry"/>.
    /// </summary>
    public List<DynamicReportSort> Sort { get; set; } = new();

    /// <summary>
    /// Member seniority for employee, address, family and specialized reports.
    /// Each report retains its own remaining date, name and record tie-breaks.
    ///   "RankSeniority"         — RAB Rank SortOrder, then Mother Org, then Rank.
    ///   "OrganizationSeniority" — Mother Org SortOrder first, then Rank.
    /// "RankSeniority" leads on the RAB (equivalent) rank, not the mother-org rank:
    /// each org curates its own MotherOrgRank ladder, so those are comparable only
    /// within one org, whereas the RAB ladder (EquivalentName SortOrder, via the
    /// RankEquivalent map) spans them all.
    /// Null/empty (or anything unrecognised) keeps Organization Seniority, the
    /// long-standing default for seniority-based reports.
    /// </summary>
    public string NominalRollSeniority { get; set; }

    /// <summary>
    /// Seniority-based report order. "UnitSeniority" orders by the Org Tree unit's
    /// SortOrder, then unit id to keep tied units together, before applying
    /// NominalRollSeniority within each unit. Units without SortOrder come last.
    /// Null/empty/unrecognised values keep the existing overall seniority order.
    /// </summary>
    public string ReportOrder { get; set; }

    /// <summary>
    /// "Servings" / "ExMember" / "Supernumerary" / "Pending" / "PendingForJoining"
    /// or null/empty for all. "Supernumerary" expands to include Pending +
    /// PendingForJoining. Same semantics as the address-location report.
    /// </summary>
    public string PostingStatusFilter { get; set; }

    /// <summary>
    /// "Permanent" / "Present" or null/empty for all. "Permanent" matches
    /// both Permanent + SpousePermanent; "Present" matches both Present +
    /// SpousePresent. Same as the address-location LocationType filter.
    /// </summary>
    public string LocationTypeFilter { get; set; }

    /// <summary>
    /// "Self" = FMID null/0 (employee's own address); numeric string =
    /// Relationship CommonCode CodeId (family member's address); null/empty
    /// = all addresses. Same as the address-location AddressOwner filter.
    /// </summary>
    public string AddressOwnerFilter { get; set; }

    /// <summary>
    /// True = only Active addresses (default); false/null = include history.
    /// </summary>
    public bool? ActiveOnly { get; set; }

    // ── Report-specific filter slots (nominal-roll family) ────────────────
    /// <summary>
    /// Stay-After-Reliever report: when true, keep only members whose reliever
    /// has actually joined RAB (RelieverEmployeeIdInEmployeeInfo IS NOT NULL).
    /// </summary>
    public bool? RelieverJoinedOnly { get; set; }

    /// <summary>
    /// Stay-After-Reliever report (inverse mode): when true, keep only members
    /// who have been posted out (PostingOrderDate IS NOT NULL) but whose
    /// reliever has NOT yet joined RAB (RelieverEmployeeIdInEmployeeInfo IS NULL).
    /// </summary>
    public bool? RelieverNotJoinedOnly { get; set; }

    /// <summary>
    /// Stay-After-Reliever report (Stand Release mode): keep every member who is
    /// in the posted-out list (PostedOutRecordId IS NOT NULL), regardless of
    /// whether a reliever was named or has joined.
    /// </summary>
    public bool? PostedOutAllOnly { get; set; }

    /// <summary>
    /// Stay-After-Reliever report (All Posted Out mode): every genuinely posted-out
    /// member — WITH a reliever and WITHOUT one — provided the posting unit is set
    /// and the member is not an ex-member. Unlike Stand Release it does not care
    /// whether a reliever was named or has joined.
    /// </summary>
    public bool? AllPostedOutOnly { get; set; }

    /// <summary>
    /// Stay-After-Reliever report (New Posting Person List mode): keep only
    /// members whose latest joinee-detail row is still pending new-joinee data
    /// entry (JoineeEntryAdded = false).
    /// </summary>
    public bool? NewPostingPendingOnly { get; set; }

    /// <summary>
    /// Long-Stay report: minimum RAB tenure threshold. Members are kept when
    /// JoiningInRab ≤ today − (<see cref="MinStayValue"/> in <see cref="MinStayUnit"/>).
    /// Null/0 disables the threshold.
    /// </summary>
    public int? MinStayValue { get; set; }
    /// <summary>"Years" (default) or "Months" — unit for <see cref="MinStayValue"/>.</summary>
    public string MinStayUnit { get; set; }

    /// <summary>
    /// Unit-Duration report: REQUIRED RAB Unit (StintUnitId) for the
    /// per-stint view. When null/0 the report returns no rows. Kept for
    /// back-compat; prefer <see cref="StintUnitIds"/> for multi-unit selection.
    /// </summary>
    public int? StintUnitId { get; set; }
    /// <summary>
    /// Unit-Duration report: one or more RAB Units for the per-stint view.
    /// When non-empty this takes precedence over <see cref="StintUnitId"/>.
    /// At least one unit (here or in StintUnitId) is required.
    /// </summary>
    public List<int> StintUnitIds { get; set; } = new();
    /// <summary>Unit-Duration overlap window start (ISO "yyyy-MM-dd"). A stint
    /// is kept when its ServiceTo is null or ≥ this date.</summary>
    public string StintOverlapFrom { get; set; }
    /// <summary>Unit-Duration overlap window end (ISO "yyyy-MM-dd"). A stint is
    /// kept when its ServiceFrom is ≤ this date.</summary>
    public string StintOverlapTo { get; set; }

    /// <summary>
    /// RFTS report bucket, read from EmployeeInfo.IsRFTSComplted:
    /// "Completed" (default) = Yes; "NotCompleted" = No or never set;
    /// "NotApplicable" = members exempt from the training. The three are
    /// mutually exclusive and together cover everyone.
    /// </summary>
    public string RftsCompletionStatus { get; set; }
    /// <summary>RFTS course-no filter — scopes the RftsTraining set the
    /// completion + latest-course aggregation pivot on. Null/empty = all.</summary>
    public string RftsCourseNo { get; set; }
    /// <summary>RFTS course-window start (ISO "yyyy-MM-dd"). Overlap lower bound.</summary>
    public string RftsDateFrom { get; set; }
    /// <summary>RFTS course-window end (ISO "yyyy-MM-dd"). Overlap upper bound.</summary>
    public string RftsDateTo { get; set; }

    /// <summary>
    /// Joining-Leave report (#15): inclusive lower bound on the joining-leave
    /// window (ISO "yyyy-MM-dd"). When both From and To are null the report
    /// defaults to members CURRENTLY on joining leave (today within the window).
    /// </summary>
    public string JoiningLeaveDateFrom { get; set; }
    /// <summary>Joining-Leave report (#15): inclusive upper bound (ISO "yyyy-MM-dd").</summary>
    public string JoiningLeaveDateTo { get; set; }

    /// <summary>
    /// Leave report (leave-application / history): inclusive lower bound on the
    /// leave window (ISO "yyyy-MM-dd"). When both From and To are null the report
    /// defaults to members CURRENTLY on leave (today within the window).
    /// </summary>
    public string LeaveDateFrom { get; set; }
    /// <summary>Leave report: inclusive upper bound (ISO "yyyy-MM-dd").</summary>
    public string LeaveDateTo { get; set; }

    // ── Movement report ("Members on Movement") ───────────────────────────
    /// <summary>Movement report: MovementType enum filter (1 Permanent | 2 Temporary). Null = all.</summary>
    public int? MovementType { get; set; }
    /// <summary>Movement report: MoveOrderType enum filter (1 CC | 2 MO | 3 Art.47 Handover | 4 Art.47 Takeover). Null = all.</summary>
    public int? MoveOrderType { get; set; }
    /// <summary>Movement report: MovementReasonId (CommonCode 'MovementReason'). Null = all.</summary>
    public int? MovementReasonId { get; set; }
    /// <summary>Movement report: DestinedRABUnitId (CommonCode 'RABUNIT') — unit being moved to. Null = all.</summary>
    public int? DestinedRABUnitId { get; set; }
    /// <summary>
    /// Movement report: returned-state filter. "NotReturned" (default — members
    /// currently on movement), "Returned", or null/"" (all). Mapped from the
    /// IsReturned flag on the movement.
    /// </summary>
    public string MovementReturnedFilter { get; set; }
    /// <summary>Movement report: DateOfRelease window lower bound (ISO "yyyy-MM-dd").</summary>
    public string MovementDateFrom { get; set; }
    /// <summary>Movement report: DateOfRelease window upper bound (ISO "yyyy-MM-dd").</summary>
    public string MovementDateTo { get; set; }

    /// <summary>
    /// Present-Status report: the selected status type ('OnDuty',
    /// 'RegularPostingOut', 'RTUOnDisciplineIssue', 'Deceased', 'Absent',
    /// 'Arrested'). Null/empty = all statuses.
    /// </summary>
    public string PresentStatusTypeFilter { get; set; }

    public ReportPaginationRequest Pagination { get; set; }
}

public class DynamicReportSort
{
    public string FieldKey { get; set; }
    /// <summary>"asc" or "desc". Default asc.</summary>
    public string Direction { get; set; } = "asc";
}
