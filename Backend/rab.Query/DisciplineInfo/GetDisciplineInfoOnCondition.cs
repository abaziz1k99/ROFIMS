using MediatR;
using System.Linq.Expressions;namespace Queries.DisciplineInfo
{

	public record GetDisciplineInfoOnCondition(Expression<Func<rab.Models.DisciplineInfo, bool>> expression): IRequest<IQueryable<rab.Models.DisciplineInfo>>;

}
