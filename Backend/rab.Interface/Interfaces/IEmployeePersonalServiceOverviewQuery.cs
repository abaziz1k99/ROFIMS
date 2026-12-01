using rab.Models;

namespace Interfaces;

/// <summary>
/// Gets a single employee's profile from vw_EmployeePersonalServiceOverview (Basic Service + Other Personal Information).
/// </summary>
public interface IEmployeePersonalServiceOverviewQuery
{
    Task<EmployeePersonalServiceOverview?> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);
}
