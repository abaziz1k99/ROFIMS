using System.Collections.Generic;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces
{
    public interface IIdentityUserMemberTypeAccessQuery
    {
        /// <summary>Returns the member-type (CommonCode.CodeId) IDs assigned to a given identity user.</summary>
        Task<List<int>> GetMemberTypeIdsByUserIdAsync(string userId);

        /// <summary>Returns one row per identity user with their assigned member-type IDs and names.</summary>
        Task<List<UserMemberTypeAccessDto>> GetAllByUserAsync();
    }
}
