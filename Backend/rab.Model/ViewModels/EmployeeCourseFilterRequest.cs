using System;
using System.Collections.Generic;

namespace ViewModels;

/// <summary>
/// Filter criteria for the Select Employee RFTS picker. The UI is a server-side
/// autocomplete (employee list can be 50k+), so the only inputs are:
///  - <see cref="Query"/>: free-text matched against FullNameEN / ServiceId / RABID
///  - <see cref="Take"/>: hard cap on returned rows (defaults to 50 server-side)
///
/// Legacy fields (RabId, ServiceId, MotherOrganization, Rank, Corps, Trade,
/// JoiningDateFrom/To) are retained on the DTO for binary compatibility with
/// other callers but no longer drive the dropdown — the controller maps
/// nothing to them on the Select Employee path.
/// </summary>
public class EmployeeCourseFilterRequest
{
    /// <summary>Free-text. Matches FullNameEN OR ServiceId OR RABID (substring).</summary>
    public string Query { get; set; }
    /// <summary>Hard cap on returned rows. Null = server default (50). Max 200.</summary>
    public int? Take { get; set; }

    // Legacy filter fields — kept for API-shape compatibility, no longer wired.
    public string ServiceId { get; set; }
    public string RabId { get; set; }
    public string MotherOrganization { get; set; }
    public string Rank { get; set; }
    public string Corps { get; set; }
    public string Trade { get; set; }
    public DateOnly? JoiningDateFrom { get; set; }
    public DateOnly? JoiningDateTo { get; set; }

    // Typed filters for the "Pending RFTS" table view (/emp-send-to-course).
    // All optional; null means "no restriction on this dimension". Matched against
    // the corresponding *Id columns on vw_EmployeeSearchInfo.
    public int? OrgId { get; set; }
    public int? MemberTypeId { get; set; }
    public int? RankId { get; set; }
    public int? TradeId { get; set; }

    /// <summary>
    /// Multiple trade code ids to match (employee's TradeId IN this set). Used by the
    /// "N/A" trade option, which collapses the per-Corps "N/A" trade codes into one
    /// dropdown entry. Takes precedence over <see cref="TradeId"/> when non-empty.
    /// </summary>
    public List<int> TradeIds { get; set; }

    /// <summary>
    /// When true, only employees already selected onto an RFTS Course / Reference
    /// (RftsCourseRefMember) are returned. /emp-send-to-course sets this so the
    /// picker offers only members who came through /emp-rfts-course-ref.
    ///
    /// Defaults to false because /emp-rfts-course-ref uses the same endpoint to
    /// build that selection in the first place — gating it there would make it
    /// impossible to ever add a new member.
    /// </summary>
    public bool OnlyCourseRefMembers { get; set; }

    /// <summary>
    /// When true, employees already selected onto an RFTS Course / Reference are
    /// excluded — one employee belongs to one course. /emp-rfts-course-ref sets
    /// this so its picker never offers someone already booked.
    ///
    /// The mirror image of <see cref="OnlyCourseRefMembers"/>; setting both would
    /// yield an empty list, and no caller does.
    /// </summary>
    public bool ExcludeCourseRefMembers { get; set; }

    /// <summary>
    /// The course being edited. Its own members are kept in the list rather than
    /// excluded by <see cref="ExcludeCourseRefMembers"/>, so an edit can uncheck
    /// and re-check them. Null when creating a new course.
    /// </summary>
    public int? CurrentCourseRefId { get; set; }
}
