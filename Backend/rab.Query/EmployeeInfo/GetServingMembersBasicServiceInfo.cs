using MediatR;
using rab.Models;

namespace Queries.EmployeeInfo;

/// <summary>
/// Gets basic service information of serving members from vw_EmployeeServiceOverview.
/// Conditions: Status = true, RABID not null, DateOfCommission not null.
/// </summary>
public record GetServingMembersBasicServiceInfo() : IRequest<List<EmployeeServiceOverview>>;
