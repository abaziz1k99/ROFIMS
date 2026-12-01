using MediatR;
using System.Linq.Expressions;namespace Queries.DisciplineInfo
{

	public record GetDisciplineInfoOnKeys(Int32 EmployeeId,Int32 DisciplineId): IRequest<IQueryable<rab.Models.DisciplineInfo>>;

}
