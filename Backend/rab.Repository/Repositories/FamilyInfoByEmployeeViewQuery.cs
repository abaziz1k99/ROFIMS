using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class FamilyInfoByEmployeeViewQuery : IFamilyInfoByEmployeeViewQuery
{
    private readonly Entity _db;

    public FamilyInfoByEmployeeViewQuery(Entity db)
    {
        _db = db;
    }

    public async Task<List<FamilyInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwFamilyInfoByEmployee
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId)
            .OrderBy(v => v.Ser)
            .ToListAsync(cancellationToken);
    }
}
