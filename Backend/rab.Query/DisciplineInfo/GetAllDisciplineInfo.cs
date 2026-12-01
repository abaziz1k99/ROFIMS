using MediatR;
using System.Linq.Expressions;namespace Queries.DisciplineInfo
{

	public record GetAllDisciplineInfo(): IRequest<IQueryable<rab.Models.DisciplineInfo>>;

}
