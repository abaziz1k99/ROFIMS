using ViewModels;

namespace Interfaces;

public interface ISupernumeraryEmpProfileQuery
{
    Task<SupernumeraryEmpProfile?> GetAsync(int employeeId, CancellationToken cancellationToken = default);
}
