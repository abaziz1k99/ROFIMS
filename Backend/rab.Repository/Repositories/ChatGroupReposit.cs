using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class ChatGroupReposit : RepositoryBase<ChatGroup>, IChatGroup
    {
        public ChatGroupReposit(IServiceProvider provider) : base(provider) { }
    }
}
