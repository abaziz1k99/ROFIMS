using MediatR;
using rab.Models;

namespace Queries.ForeignVisitInfo;

public record GetForeignVisitInfoByEmployeeView(int EmployeeId) : IRequest<List<ForeignVisitInfoByEmployeeView>>;
