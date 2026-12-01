using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class EducationInfoByEmployeeViewQuery : IEducationInfoByEmployeeViewQuery
{
    private readonly Entity _db;

    public EducationInfoByEmployeeViewQuery(Entity db) => _db = db;

    public async Task<List<EducationInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwEducationInfoByEmployee
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId)
            .OrderBy(v => v.Ser)
            .ToListAsync(cancellationToken);
    }
}
