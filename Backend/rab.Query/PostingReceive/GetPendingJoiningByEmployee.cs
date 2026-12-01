using MediatR;
using rab.Models;

namespace Queries.PostingReceive;

/// <summary>
/// Looks up a single employee's ACTIVE pending-joining rows (approved posting
/// order, not yet received, not cancelled) across New AND Inter posting.
/// Used by the Movement form to auto-apply the pending-posting handover when a
/// member is added via search: lock Movement type to Permanent, hide the
/// Destination section, stamp the row's transfer unit / notesheet / posting
/// order onto the movement — and to warn when a movement already exists.
/// </summary>
public record GetPendingJoiningByEmployeeRequest(int EmployeeId)
    : IRequest<List<VwPendingPostingJoining>>;
