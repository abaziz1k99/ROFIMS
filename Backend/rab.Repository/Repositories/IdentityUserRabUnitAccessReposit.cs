using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class IdentityUserRabUnitAccessReposit : RepositoryBase<IdentityUserRabUnitAccess>, IIdentityUserRabUnitAccess
    {
        public IdentityUserRabUnitAccessReposit(IServiceProvider provider) : base(provider) { }
    }
}
