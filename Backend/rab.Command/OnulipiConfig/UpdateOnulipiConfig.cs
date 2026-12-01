using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.OnulipiConfig
{
	public record UpdateOnulipiConfig(rab.Models.OnulipiConfig Model) : IRequest<ResultViewModel>;
}
