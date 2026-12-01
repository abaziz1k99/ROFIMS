using rab.Models;

namespace Interfaces;

public interface IExBdLeaveApplicationProgressQuery
{
    Task<List<ExBdLeaveApplicationProgress>> GetByEmployeeAsync(int employeeId, CancellationToken cancellationToken = default);
}
