using MediatR;
using rab.Models;

namespace Queries.PreviousRABServiceInfo;

public record GetPreviousRABServiceViewByEmployeeId(int EmployeeID) : IRequest<List<VwPreviousRABServiceInfo>>;
