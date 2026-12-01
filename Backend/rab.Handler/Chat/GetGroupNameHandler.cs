using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.Chat;

namespace Handler.Chat
{
    public class GetGroupNameHandler : IRequestHandler<GetGroupName, string>
    {
        private readonly IChatGroup _groupRepo;

        public GetGroupNameHandler(IChatGroup groupRepo)
        {
            _groupRepo = groupRepo;
        }

        public async Task<string> Handle(GetGroupName request, CancellationToken cancellationToken)
        {
            var groups = await _groupRepo.FindByConditionAsync(g => g.GroupId == request.GroupId);
            var g = groups.FirstOrDefault();
            return g?.GroupName ?? "";
        }
    }
}
