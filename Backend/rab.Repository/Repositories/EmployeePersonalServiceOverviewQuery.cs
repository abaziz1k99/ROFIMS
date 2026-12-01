using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class EmployeePersonalServiceOverviewQuery : IEmployeePersonalServiceOverviewQuery
{
    private readonly Entity _db;

    public EmployeePersonalServiceOverviewQuery(Entity db)
    {
        _db = db;
    }

    public async Task<EmployeePersonalServiceOverview?> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwEmployeePersonalServiceOverview
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
