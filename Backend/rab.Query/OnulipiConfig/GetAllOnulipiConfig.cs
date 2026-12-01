using MediatR;

namespace Queries.OnulipiConfig
{
	public record GetAllOnulipiConfig() : IRequest<IQueryable<rab.Models.OnulipiConfig>>;
}
