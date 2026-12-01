using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RABUnitAOR
{

	public record UpdateRABUnitAOR(rab.Models.RABUnitAOR Model): IRequest<ResultViewModel>;

}
