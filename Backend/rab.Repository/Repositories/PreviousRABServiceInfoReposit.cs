using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class PreviousRABServiceInfoReposit : RepositoryBase<rab.Models.PreviousRABServiceInfo>, IPreviousRABServiceInfo
    {
        public PreviousRABServiceInfoReposit(IServiceProvider provider) : base(provider)
        {
        }
    }
}
