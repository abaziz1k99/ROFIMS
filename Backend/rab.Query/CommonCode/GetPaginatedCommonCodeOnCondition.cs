using MediatR;
using System.Linq.Expressions;
using ViewModels;
namespace Queries.CommonCode
{

	public record GetPaginatedCommonCodeOnCondition(Expression<Func<rab.Models.CommonCode, bool>> expression,Pagination paginated): IRequest<List<rab.Models.CommonCode>>;

}
