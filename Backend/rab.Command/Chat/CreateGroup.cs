using MediatR;
using ViewModels;

namespace Commands.Chat
{
    public record CreateGroup(
        string CreatorUserId,
        string GroupName,
        IReadOnlyList<string> MemberUserIds
    ) : IRequest<ResultViewModel>;
}
