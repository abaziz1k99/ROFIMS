using MediatR;

namespace Queries.Chat
{
    public record GetGroupName(long GroupId) : IRequest<string>;
}
