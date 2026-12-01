using rab.Models;

namespace Interfaces;

public interface IPreviousRABServiceViewQuery
{
    Task<List<VwPreviousRABServiceInfo>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);
}
