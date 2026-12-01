using ViewModels;
using MediatR;

namespace Commands.OnulipiConfig
{
	public record DeleteOnulipiConfig(int ConfigId) : IRequest<ResultViewModel>;
}
