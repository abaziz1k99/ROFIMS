using rab.Models;

namespace Interfaces;

public interface IEmployeeSearchInfoQuery
{
    /// <summary>
    /// Gets employee search display info from vw_EmployeeSearchInfo by EmployeeID.
    /// Returns null if not found.
    /// </summary>
    Task<EmployeeSearchInfo?> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);
}
