using rab.Models;

namespace Interfaces;

public interface ICourseInfoByEmployeeViewQuery
{
    Task<List<CourseInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);
}
