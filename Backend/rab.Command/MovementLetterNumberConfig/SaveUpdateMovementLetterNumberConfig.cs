using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.MovementLetterNumberConfig
{
	public record SaveUpdateMovementLetterNumberConfig(
		Expression<Func<rab.Models.MovementLetterNumberConfig, bool>> expression,
		rab.Models.MovementLetterNumberConfig Model
	) : IRequest<ResultViewModel>;
}
