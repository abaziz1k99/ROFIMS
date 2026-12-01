using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.Bank
{

	public record SaveUpdateBank(Expression<Func<rab.Models.Bank,bool>>expression,rab.Models.Bank Model): IRequest<ResultViewModel>;

}
