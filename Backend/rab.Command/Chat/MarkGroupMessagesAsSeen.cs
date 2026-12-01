using MediatR;
using ViewModels;

namespace Commands.Chat
{
    public record MarkGroupMessagesAsSeen(
        long GroupId,
        string UserId,
        long[] MessageIds
    ) : IRequest<ResultViewModel>;
}
