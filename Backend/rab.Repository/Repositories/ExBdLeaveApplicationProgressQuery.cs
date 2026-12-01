using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class ExBdLeaveApplicationProgressQuery : IExBdLeaveApplicationProgressQuery
{
    private readonly Entity _db;

    public ExBdLeaveApplicationProgressQuery(Entity db)
    {
        _db = db;
    }

    public async Task<List<ExBdLeaveApplicationProgress>> GetByEmployeeAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwExBdLeaveApplicationProgress
            .AsNoTracking()
            .Where(v => !v.IsDeleted && v.ApplicantEmployeeId == employeeId)
            .OrderByDescending(v => v.ExBdLeaveApplicationId)
            .ToListAsync(cancellationToken);
    }
}
