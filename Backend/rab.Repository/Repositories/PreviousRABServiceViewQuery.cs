using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class PreviousRABServiceViewQuery : IPreviousRABServiceViewQuery
{
    private readonly Entity _db;

    public PreviousRABServiceViewQuery(Entity db)
    {
        _db = db;
    }

    public async Task<List<VwPreviousRABServiceInfo>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwPreviousRABServiceInfo
            .AsNoTracking()
            // Newest entry first (descending entry serial); the most recently added
            // record — typically the currently-active "Present" one — lands on top.
            .Where(v => v.EmployeeID == employeeId).OrderByDescending(x => x.PreviousRABServiceID)
            .ToListAsync(cancellationToken);
    }
}
