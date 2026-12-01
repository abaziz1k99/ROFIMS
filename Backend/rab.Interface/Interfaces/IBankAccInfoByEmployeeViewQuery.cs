using rab.Models;

namespace Interfaces;

public interface IBankAccInfoByEmployeeViewQuery
{
    Task<List<BankAccInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);
}
