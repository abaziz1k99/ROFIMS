using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.Posting;

/// <summary>Get the latest removal history for each of the given employee IDs (across all postings).</summary>
public record GetRemovalHistoryByEmployeeIdsRequest(
    List<int> EmployeeIds
) : IRequest<List<EmployeeRemovalInfoVm>>;
