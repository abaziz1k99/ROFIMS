using System;
using System.Linq.Expressions;
using MediatR;

namespace Queries.MovementLetterNumberConfig
{
	public record GetMovementLetterNumberConfigOnCondition(
		Expression<Func<rab.Models.MovementLetterNumberConfig, bool>> expression
	) : IRequest<IQueryable<rab.Models.MovementLetterNumberConfig>>;
}
