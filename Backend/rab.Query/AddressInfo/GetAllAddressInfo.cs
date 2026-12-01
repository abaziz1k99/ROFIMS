using MediatR;
using System.Linq.Expressions;namespace Queries.AddressInfo
{

	public record GetAllAddressInfo(): IRequest<IQueryable<rab.Models.AddressInfo>>;

}
