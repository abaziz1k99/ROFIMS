using MediatR;
using rab.Models;

namespace Queries.DisciplineInfo;

public record GetDisciplineInfoByEmployeeView(int EmployeeId) : IRequest<List<DisciplineInfoByEmployeeView>>;
