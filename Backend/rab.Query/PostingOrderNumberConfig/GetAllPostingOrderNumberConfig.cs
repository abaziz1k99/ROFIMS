using MediatR;

namespace Queries.PostingOrderNumberConfig
{
	public record GetAllPostingOrderNumberConfig() : IRequest<IQueryable<rab.Models.PostingOrderNumberConfig>>;
}
