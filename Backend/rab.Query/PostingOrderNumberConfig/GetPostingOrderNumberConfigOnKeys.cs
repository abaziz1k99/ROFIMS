using MediatR;

namespace Queries.PostingOrderNumberConfig
{
	public record GetPostingOrderNumberConfigOnKeys(int ConfigId) : IRequest<IQueryable<rab.Models.PostingOrderNumberConfig>>;
}
