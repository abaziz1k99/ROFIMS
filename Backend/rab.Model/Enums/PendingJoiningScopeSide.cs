namespace rab.Model.Enums;

/// <summary>
/// Which side of an inter-posting movement the org-tree scope filter matches on
/// in vw_PendingPostingJoining. New posting always uses <see cref="Destination"/>.
/// For inter posting the two pending pages each look at one side:
///   • <see cref="Destination"/> — receiving/transfer-unit page: show a row only when
///     the "Transfer To" unit is in the caller's scope (members coming INTO the unit).
///   • <see cref="Source"/> — HQ pending-inter-posting-joining page: show a row only when
///     the "From" unit (member's current active placement) is in scope (members leaving).
///   • <see cref="Both"/> — legacy either-side rule, kept for the report / cancelled-list callers.
/// A full-access caller's closure covers every unit, so any of these still returns all rows.
/// </summary>
public enum PendingJoiningScopeSide
{
    Both = 0,
    Source = 1,
    Destination = 2
}
