using System.Collections.Generic;
using MediatR;
using rab.Models;
using ViewModels;

namespace Queries.Posting;

/// <summary>
/// Get the most recent cancelled posting (joining cancelled) per employee, for the
/// given posting type ("NewPosting" or "InterPosting"). Drives the "previous posting
/// cancelled" note in the note-sheet / posting-order remarks column.
/// </summary>
public record GetLastCancelledInterPostingByEmployeeIdsRequest(
    List<int> EmployeeIds,
    string PostingType = rab.Models.PostingType.InterPosting
) : IRequest<List<CancelledInterPostingInfoVm>>;
