using MediatR;
using System.Linq.Expressions;namespace Queries.CommonCode
{

	public record GetCommonCodeOnCondition(Expression<Func<rab.Models.CommonCode, bool>> expression): IRequest<IQueryable<rab.Models.CommonCode>>;

}
