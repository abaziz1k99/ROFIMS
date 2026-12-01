using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.PostingOrderNumberConfig
{
	public record UpdatePostingOrderNumberConfig(rab.Models.PostingOrderNumberConfig Model) : IRequest<ResultViewModel>;
}
