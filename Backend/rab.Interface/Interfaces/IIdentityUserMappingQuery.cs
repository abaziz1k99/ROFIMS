using System.Collections.Generic;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces
{
    public interface IIdentityUserMappingQuery
    {
        Task<List<IdentityUserMappingDto>> GetMappingDtosAsync();
        Task<List<EmployeeDropdownDto>> GetEmployeesForDropdownAsync(string search = null);
        /// <summary>Returns only employees that have an IdentityUserMapping entry (actual system users).</summary>
        Task<List<ApprovalPersonDropdownDto>> GetMappedEmployeesForDropdownAsync(string search = null);
        /// <summary>Returns the Identity UserId for the given EmployeeId, or null if not mapped.</summary>
        Task<string> GetUserIdByEmployeeIdAsync(int employeeId);
        /// <summary>Returns the EmployeeId for the given Identity UserId, or null if not mapped.</summary>
        Task<int?> GetEmployeeIdByUserIdAsync(string userId);
    }
}
