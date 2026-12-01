using MediatR;
using ViewModels;

namespace Commands.Chat
{
    public record LeaveGroup(long GroupId, string UserId) : IRequest<ResultViewModel>;
}
