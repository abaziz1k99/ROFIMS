using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RABUnitAOR
{

	public record SaveUpdateRABUnitAOR(Expression<Func<rab.Models.RABUnitAOR,bool>>expression,rab.Models.RABUnitAOR Model): IRequest<ResultViewModel>;

}
