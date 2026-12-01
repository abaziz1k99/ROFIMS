using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.AddressInfo
{

	public record InsertAddressInfo(rab.Models.AddressInfo Model): IRequest<ResultViewModel>;

}
