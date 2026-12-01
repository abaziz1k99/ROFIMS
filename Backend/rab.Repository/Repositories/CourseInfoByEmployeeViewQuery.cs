using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class CourseInfoByEmployeeViewQuery : ICourseInfoByEmployeeViewQuery
{
    private readonly Entity _db;

    public CourseInfoByEmployeeViewQuery(Entity db) => _db = db;

    public async Task<List<CourseInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwCourseInfoByEmployee
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId)
            .OrderBy(v => v.Ser)
            .ToListAsync(cancellationToken);
    }
}
