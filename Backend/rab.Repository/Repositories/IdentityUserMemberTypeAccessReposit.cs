using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class IdentityUserMemberTypeAccessReposit : RepositoryBase<IdentityUserMemberTypeAccess>, IIdentityUserMemberTypeAccess
    {
        public IdentityUserMemberTypeAccessReposit(IServiceProvider provider) : base(provider) { }
    }
}
