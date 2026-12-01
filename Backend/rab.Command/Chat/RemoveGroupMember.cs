using MediatR;
using ViewModels;

namespace Commands.Chat
{
    public record RemoveGroupMember(
        long GroupId,
        string RequestedByUserId,
        string UserIdToRemove
    ) : IRequest<ResultViewModel>;
}
