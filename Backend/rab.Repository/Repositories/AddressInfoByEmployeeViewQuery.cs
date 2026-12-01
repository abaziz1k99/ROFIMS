using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class AddressInfoByEmployeeViewQuery : IAddressInfoByEmployeeViewQuery
{
    private readonly Entity _db;

    public AddressInfoByEmployeeViewQuery(Entity db) => _db = db;

    public async Task<List<AddressInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwAddressInfoByEmployee
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId && v.Active == true)
            .OrderBy(v => v.Ser)
            .ToListAsync(cancellationToken);
    }
}
