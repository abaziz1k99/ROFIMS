using MediatR;
using ViewModels;

namespace Commands.Chat
{
    public record RenameGroup(
        long GroupId,
        string RequestedByUserId,
        string NewGroupName,
        string RenamerDisplayName
    ) : IRequest<ResultViewModel>;
}
