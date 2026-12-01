using rab.Models;

namespace Interfaces;

public interface IPromotionInfoByEmployeeViewQuery
{
    Task<List<PromotionInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);
}
