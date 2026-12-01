using rab.Models;

namespace Interfaces;

public interface IDisciplineInfoByEmployeeViewQuery
{
    Task<List<DisciplineInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);
}
