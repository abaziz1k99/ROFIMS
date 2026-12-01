using MediatR;
using ViewModels;

namespace Commands.Chat
{
    public record SendDirectMessage(
        string SenderUserId,
        string ReceiverUserId,
        string MessageContent,
        string Attachments = null
    ) : IRequest<ResultViewModel>;
}
