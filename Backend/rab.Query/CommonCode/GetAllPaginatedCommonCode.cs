using MediatR;
using System.Linq.Expressions;
using ViewModels;
namespace Queries.CommonCode
{

	public record GetAllPaginatedCommonCode(Pagination Paginated): IRequest<List<rab.Models.CommonCode>>;

}
