using rab.Models;

namespace Interfaces;

public interface IForeignVisitInfoByEmployeeViewQuery
{
    Task<List<ForeignVisitInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);
}
