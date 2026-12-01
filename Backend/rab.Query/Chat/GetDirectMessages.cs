using MediatR;

namespace Queries.Chat
{
    public record GetDirectMessages(
        string UserId,
        string OtherUserId,
        int PageNumber = 1,
        int PageSize = 50
    ) : IRequest<List<rab.Models.DirectMessage>>;
}
