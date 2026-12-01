using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RABUnitLocation
{

	public record DeleteRABUnitLocation(Int32 UnitLocationId): IRequest<ResultViewModel>;

}
