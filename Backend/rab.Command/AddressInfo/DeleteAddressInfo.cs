using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.AddressInfo
{

	public record DeleteAddressInfo(Int32 EmployeeID,Int32 AddressId): IRequest<ResultViewModel>;

}
