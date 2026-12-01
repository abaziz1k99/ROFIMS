using MediatR;

namespace Queries.OnulipiConfig
{
	public record GetOnulipiConfigByPostingType(string PostingType) : IRequest<IQueryable<rab.Models.OnulipiConfig>>;
}
