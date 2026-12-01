using MediatR;
using System.Linq.Expressions;namespace Queries.AddressInfo
{

	public record GetAddressInfoOnCondition(Expression<Func<rab.Models.AddressInfo, bool>> expression): IRequest<IQueryable<rab.Models.AddressInfo>>;

}
