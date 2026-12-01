using MediatR;
using rab.Models;

namespace Queries.EmployeeInfo;

/// <summary>
/// Gets basic service information of ex-members (PostingStatus = ExMember).
/// RAB Unit from Top 1 PreviousRABServiceInfo ORDER BY ServiceFrom DESC.
/// </summary>
public record GetExMembersBasicServiceInfo() : IRequest<List<EmployeeServiceOverview>>;
