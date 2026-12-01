using MediatR;
using System.Linq.Expressions;namespace Queries.AddressInfo
{

	public record GetAddressInfoOnKeys(Int32 EmployeeID,Int32 AddressId): IRequest<IQueryable<rab.Models.AddressInfo>>;

}
