using rab.Models;

namespace Interfaces;

public interface IAddressInfoByEmployeeViewQuery
{
    Task<List<AddressInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);
}
