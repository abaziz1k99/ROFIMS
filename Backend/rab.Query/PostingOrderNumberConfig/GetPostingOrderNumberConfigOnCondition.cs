using System;
using System.Linq.Expressions;
using MediatR;

namespace Queries.PostingOrderNumberConfig
{
	public record GetPostingOrderNumberConfigOnCondition(
		Expression<Func<rab.Models.PostingOrderNumberConfig, bool>> expression
	) : IRequest<IQueryable<rab.Models.PostingOrderNumberConfig>>;
}
