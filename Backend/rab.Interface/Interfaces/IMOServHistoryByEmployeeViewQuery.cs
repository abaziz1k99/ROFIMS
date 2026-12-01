using rab.Models;

namespace Interfaces;

public interface IMOServHistoryByEmployeeViewQuery
{
    Task<List<MOServHistoryByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);
}
