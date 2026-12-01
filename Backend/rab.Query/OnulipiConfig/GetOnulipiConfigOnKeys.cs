using MediatR;

namespace Queries.OnulipiConfig
{
	public record GetOnulipiConfigOnKeys(int ConfigId) : IRequest<IQueryable<rab.Models.OnulipiConfig>>;
}
