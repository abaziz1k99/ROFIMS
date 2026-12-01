using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RABUnitCamp
{

	public record DeleteRABUnitCamp(Int32 CampId): IRequest<ResultViewModel>;

}
