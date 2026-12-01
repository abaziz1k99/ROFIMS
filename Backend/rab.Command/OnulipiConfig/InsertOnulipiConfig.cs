using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.OnulipiConfig
{
	public record InsertOnulipiConfig(rab.Models.OnulipiConfig Model) : IRequest<ResultViewModel>;
}
