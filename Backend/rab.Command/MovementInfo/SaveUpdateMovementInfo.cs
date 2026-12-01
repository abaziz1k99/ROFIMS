using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.MovementInfo
{

	public record SaveUpdateMovementInfo(Expression<Func<rab.Models.MovementInfo,bool>>expression,rab.Models.MovementInfo Model): IRequest<ResultViewModel>;

}
