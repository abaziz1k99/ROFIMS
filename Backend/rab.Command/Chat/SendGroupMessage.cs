using MediatR;
using ViewModels;

namespace Commands.Chat
{
    public record SendGroupMessage(
        string SenderUserId,
        long GroupId,
        string MessageContent,
        string Attachments = null
    ) : IRequest<ResultViewModel>;
}
