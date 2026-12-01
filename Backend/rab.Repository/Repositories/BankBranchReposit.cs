
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class BankBranchReposit : RepositoryBase<BankBranch>, IBankBranch
    {
        public BankBranchReposit(IServiceProvider provider) : base(provider)
        {
        }
    }
}
