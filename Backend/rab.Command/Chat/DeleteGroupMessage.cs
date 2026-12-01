using MediatR;
using ViewModels;

namespace Commands.Chat
{
    public record DeleteGroupMessage(long MessageId, string UserId) : IRequest<ResultViewModel>;
}
