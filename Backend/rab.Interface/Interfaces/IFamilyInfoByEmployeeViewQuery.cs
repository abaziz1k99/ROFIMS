using rab.Models;

namespace Interfaces;

/// <summary>
/// Gets family information list from vw_FamilyInfoByEmployee by EmployeeID.
/// </summary>
public interface IFamilyInfoByEmployeeViewQuery
{
    Task<List<FamilyInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);
}
