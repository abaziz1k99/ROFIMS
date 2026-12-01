using MediatR;
using rab.Models;

namespace Queries.EmployeeInfo;

/// <summary>
/// Gets employee search display info from vw_EmployeeSearchInfo by EmployeeID.
/// Returns null if not found.
/// </summary>
public record GetEmployeeSearchInfo(int EmployeeID) : IRequest<EmployeeSearchInfo?>;
