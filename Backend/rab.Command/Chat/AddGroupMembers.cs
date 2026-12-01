using MediatR;
using ViewModels;

namespace Commands.Chat
{
    public record AddGroupMembers(
        long GroupId,
        string RequestedByUserId,
        IReadOnlyList<string> UserIdsToAdd
    ) : IRequest<ResultViewModel>;
}
