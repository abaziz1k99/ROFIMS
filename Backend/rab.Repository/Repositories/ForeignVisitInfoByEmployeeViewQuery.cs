using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class ForeignVisitInfoByEmployeeViewQuery : IForeignVisitInfoByEmployeeViewQuery
{
    private readonly Entity _db;

    public ForeignVisitInfoByEmployeeViewQuery(Entity db) => _db = db;

    public async Task<List<ForeignVisitInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwForeignVisitInfoByEmployee
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId)
            .OrderBy(v => v.Ser)
            .ToListAsync(cancellationToken);
    }
}
