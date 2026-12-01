using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class DirectMessageReposit : RepositoryBase<DirectMessage>, IDirectMessage
    {
        public DirectMessageReposit(IServiceProvider provider) : base(provider) { }
    }
}
