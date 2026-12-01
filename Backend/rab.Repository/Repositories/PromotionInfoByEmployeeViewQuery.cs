using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class PromotionInfoByEmployeeViewQuery : IPromotionInfoByEmployeeViewQuery
{
    private readonly Entity _db;

    public PromotionInfoByEmployeeViewQuery(Entity db) => _db = db;

    public async Task<List<PromotionInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwPromotionInfoByEmployee
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId)
            .OrderBy(v => v.Ser)
            .ToListAsync(cancellationToken);
    }
}
