using MediatR;
using ViewModels;

namespace Commands.Chat
{
    public record MarkDirectMessagesAsSeen(string ReceiverUserId, string SenderUserId)
        : IRequest<ResultViewModel>;
}
