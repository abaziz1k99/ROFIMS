using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class EmployeeSearchInfoQuery : IEmployeeSearchInfoQuery
{
    private readonly Entity _db;

    public EmployeeSearchInfoQuery(Entity db)
    {
        _db = db;
    }

    public async Task<EmployeeSearchInfo?> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwEmployeeSearchInfo
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
