using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class ChatGroupMemberReposit : RepositoryBase<ChatGroupMember>, IChatGroupMember
    {
        public ChatGroupMemberReposit(IServiceProvider provider) : base(provider) { }
    }
}
