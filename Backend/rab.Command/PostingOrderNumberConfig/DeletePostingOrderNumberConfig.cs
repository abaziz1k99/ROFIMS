using ViewModels;
using MediatR;

namespace Commands.PostingOrderNumberConfig
{
	public record DeletePostingOrderNumberConfig(int ConfigId) : IRequest<ResultViewModel>;
}
