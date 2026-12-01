using MediatR;
using ViewModels;

namespace Commands.Chat
{
    public record DeleteGroup(
        long GroupId,
        string RequestedByUserId
    ) : IRequest<ResultViewModel>;
}
