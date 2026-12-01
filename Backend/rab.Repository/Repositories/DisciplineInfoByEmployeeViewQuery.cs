using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class DisciplineInfoByEmployeeViewQuery : IDisciplineInfoByEmployeeViewQuery
{
    private readonly Entity _db;

    public DisciplineInfoByEmployeeViewQuery(Entity db) => _db = db;

    public async Task<List<DisciplineInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwDisciplineInfoByEmployee
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId)
            .OrderBy(v => v.Ser)
            .ToListAsync(cancellationToken);
    }
}
