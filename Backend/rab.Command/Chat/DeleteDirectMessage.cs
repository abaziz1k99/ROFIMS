using MediatR;
using ViewModels;

namespace Commands.Chat
{
    public record DeleteDirectMessage(long MessageId, string UserId)
        : IRequest<ResultViewModel>;
}
