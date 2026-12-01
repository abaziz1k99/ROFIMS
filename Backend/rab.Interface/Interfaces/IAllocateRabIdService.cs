using ViewModels;

namespace Interfaces;

public interface IAllocateRabIdService
{
    Task<List<AllocateRabIdResultItem>> AllocateRabIdForEmployeesAsync(
        List<int> employeeIds,
        CancellationToken cancellationToken = default);
}
