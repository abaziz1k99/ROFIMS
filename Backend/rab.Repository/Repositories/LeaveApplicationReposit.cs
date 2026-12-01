using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class LeaveApplicationReposit : RepositoryBase<LeaveApplication>, ILeaveApplication
    {
        public LeaveApplicationReposit(IServiceProvider provider) : base(provider)
        {
        }
    }
}
