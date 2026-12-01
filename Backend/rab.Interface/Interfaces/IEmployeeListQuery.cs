using rab.Models;

namespace Interfaces;

public interface IEmployeeListQuery
{
    Task<List<EmployeeList>> GetByOrgIdsAndMemberTypeAsync(
        List<int> orgIds,
        int memberTypeId,
        CancellationToken cancellationToken = default);
}
