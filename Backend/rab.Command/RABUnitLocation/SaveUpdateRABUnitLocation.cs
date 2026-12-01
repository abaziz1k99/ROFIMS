using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RABUnitLocation
{

	public record SaveUpdateRABUnitLocation(Expression<Func<rab.Models.RABUnitLocation,bool>>expression,rab.Models.RABUnitLocation Model): IRequest<ResultViewModel>;

}
