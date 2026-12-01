using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class MOServHistoryByEmployeeViewQuery : IMOServHistoryByEmployeeViewQuery
{
    private readonly Entity _db;

    public MOServHistoryByEmployeeViewQuery(Entity db) => _db = db;

    public async Task<List<MOServHistoryByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwMOServHistoryByEmployee
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId)
            .OrderBy(v => v.Ser)
            .ToListAsync(cancellationToken);
    }
}
