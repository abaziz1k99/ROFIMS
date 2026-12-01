using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class DirectPostingHistoryReposit : RepositoryBase<rab.Models.DirectPostingHistory>, IDirectPostingHistory
    {
        public DirectPostingHistoryReposit(IServiceProvider provider) : base(provider)
        {
        }
    }
}
