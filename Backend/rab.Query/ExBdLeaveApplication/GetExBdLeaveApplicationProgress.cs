using MediatR;
using rab.Models;

namespace Queries.ExBdLeaveApplication;

public record GetExBdLeaveApplicationProgress(int EmployeeId) : IRequest<List<ExBdLeaveApplicationProgress>>;
