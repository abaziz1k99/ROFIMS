using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RABUnitCamp
{

	public record SaveUpdateRABUnitCamp(Expression<Func<rab.Models.RABUnitCamp,bool>>expression,rab.Models.RABUnitCamp Model): IRequest<ResultViewModel>;

}
