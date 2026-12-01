using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class IdentityUserMappingReposit : RepositoryBase<IdentityUserMapping>, IIdentityUserMapping
    {
        public IdentityUserMappingReposit(IServiceProvider provider) : base(provider) { }
    }
}
