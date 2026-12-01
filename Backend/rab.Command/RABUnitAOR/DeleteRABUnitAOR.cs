using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RABUnitAOR
{

	public record DeleteRABUnitAOR(Int32 AORId): IRequest<ResultViewModel>;

}
