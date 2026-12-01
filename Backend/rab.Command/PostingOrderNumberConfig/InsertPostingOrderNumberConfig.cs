using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.PostingOrderNumberConfig
{
	public record InsertPostingOrderNumberConfig(rab.Models.PostingOrderNumberConfig Model) : IRequest<ResultViewModel>;
}
