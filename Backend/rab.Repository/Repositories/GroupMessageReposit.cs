using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class GroupMessageReposit : RepositoryBase<GroupMessage>, IGroupMessage
    {
        public GroupMessageReposit(IServiceProvider provider) : base(provider) { }
    }
}
