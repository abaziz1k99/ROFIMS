using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class BankAccInfoByEmployeeViewQuery : IBankAccInfoByEmployeeViewQuery
{
    private readonly Entity _db;

    public BankAccInfoByEmployeeViewQuery(Entity db) => _db = db;

    public async Task<List<BankAccInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwBankAccInfoByEmployee
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId)
            .OrderBy(v => v.Ser)
            .ToListAsync(cancellationToken);
    }
}
