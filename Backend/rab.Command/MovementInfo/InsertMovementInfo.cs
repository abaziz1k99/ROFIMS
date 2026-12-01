using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.MovementInfo
{

	public record InsertMovementInfo(rab.Models.MovementInfo Model): IRequest<ResultViewModel>;

}
