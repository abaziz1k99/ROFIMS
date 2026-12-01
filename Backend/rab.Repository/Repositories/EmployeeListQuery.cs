using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class EmployeeListQuery : IEmployeeListQuery
{
    private readonly Entity _db;

    public EmployeeListQuery(Entity db)
    {
        _db = db;
    }

    public async Task<List<EmployeeList>> GetByOrgIdsAndMemberTypeAsync(
        List<int> orgIds,
        int memberTypeId,
        CancellationToken cancellationToken = default)
    {
        if (orgIds == null || orgIds.Count == 0)
            return new List<EmployeeList>();

        // Filter by PostingStatus = Supernumerary, org/member type (EmployeeInfo.MemberType), and RAB ID not yet allocated (null or empty). Priority: JoiningDate first, then rank SortOrder.
        return await _db.VwEmployeeList
            .AsNoTracking()
            .Where(v => v.PostingStatus == PostingStatus.Supernumerary
                && v.OrgId != null && orgIds.Contains(v.OrgId.Value) && v.MemberTypeId == memberTypeId
                && (v.RABID == null || v.RABID.Trim() == ""))
            .OrderBy(v => v.JoiningDate ?? DateOnly.MaxValue)
            .ThenBy(v => v.RankSortOrder ?? int.MaxValue)
            .ToListAsync(cancellationToken);
    }
}
