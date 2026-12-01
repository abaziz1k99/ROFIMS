using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.AddressInfo
{

	public record SaveUpdateAddressInfo(Expression<Func<rab.Models.AddressInfo,bool>>expression,rab.Models.AddressInfo Model): IRequest<ResultViewModel>;

}
