using rab.Models;

namespace Interfaces;

public interface IEducationInfoByEmployeeViewQuery
{
    Task<List<EducationInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);
}
