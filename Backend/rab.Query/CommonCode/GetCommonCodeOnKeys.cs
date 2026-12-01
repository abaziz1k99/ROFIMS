using MediatR;
using System.Linq.Expressions;namespace Queries.CommonCode
{

	public record GetCommonCodeOnKeys(Int32 CodeId): IRequest<IQueryable<rab.Models.CommonCode>>;

}
