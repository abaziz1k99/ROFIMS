using System.Linq;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class LeaveInfoByEmployeeViewQuery : ILeaveInfoByEmployeeViewQuery
{
    private readonly Entity _db;

    public LeaveInfoByEmployeeViewQuery(Entity db) => _db = db;

    public async Task<List<LeaveInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwLeaveInfoByEmployee
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId)
            .OrderBy(v => v.Ser)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<LeaveInfoByEmployeeView>> GetByEmployeeIdAndYearAsync(int employeeId, int year, CancellationToken cancellationToken = default)
    {
        var startOfYear = new DateTimeOffset(year, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var startOfNextYear = new DateTimeOffset(year + 1, 1, 1, 0, 0, 0, TimeSpan.Zero);

        return await _db.VwLeaveInfoByEmployee
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId &&
                ((v.DurationFrom >= startOfYear && v.DurationFrom < startOfNextYear) ||
                 (v.DurationTo >= startOfYear && v.DurationTo < startOfNextYear)))
            .OrderBy(v => v.Ser)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<LeaveInfoSummaryItem>> GetSummaryByEmployeeAndYearAsync(int employeeId, int year, CancellationToken cancellationToken = default)
    {
        var startOfYear = new DateTimeOffset(year, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var startOfNextYear = new DateTimeOffset(year + 1, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var list = await _db.VwLeaveInfoByEmployee
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId &&
                ((v.DurationFrom >= startOfYear && v.DurationFrom < startOfNextYear) ||
                 (v.DurationTo >= startOfYear && v.DurationTo < startOfNextYear)))
            .GroupBy(v => new { v.TypeOfLeaveId, v.TypeOfLeave })
            .Select(g => new LeaveInfoSummaryItem
            {
                TypeOfLeave = g.Key.TypeOfLeave ?? string.Empty,
                Count = g.Count()
            })
            .OrderBy(x => x.TypeOfLeave)
            .ToListAsync(cancellationToken);
        return list;
    }
}
