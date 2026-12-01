using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RABUnitCamp
{

	public record InsertRABUnitCamp(rab.Models.RABUnitCamp Model): IRequest<ResultViewModel>;

}
