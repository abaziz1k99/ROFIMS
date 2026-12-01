using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Queries.Posting;
using rab.Models;
using Data;

namespace Handler.Posting;

public class GetDraftInterPostingEmployeesHandler : IRequestHandler<GetDraftInterPostingEmployeesRequest, List<VwDraftInterPostingWithEmployees>>
{
    private readonly Entity _db;

    public GetDraftInterPostingEmployeesHandler(Entity db) => _db = db;

    public async Task<List<VwDraftInterPostingWithEmployees>> Handle(GetDraftInterPostingEmployeesRequest request, CancellationToken cancellationToken)
    {
        if (_db.OrganizationScopeRestricted && !await _db.DraftInterPostingMaster.AnyAsync(m => m.Id == request.DraftInterPostingMasterId, cancellationToken)) return new();
        var param = new SqlParameter("@DraftInterPostingMasterId", request.DraftInterPostingMasterId);

        var rows = await _db.VwDraftInterPostingWithEmployees
            .FromSqlRaw("EXEC [dbo].[sp_GetDraftInterPostingEmployees] @DraftInterPostingMasterId", param)
            // EXEC cannot be composed with EF filters; the whole parent document was checked above.
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        await InterPostingWorkplaceSnapshots.ApplyToDraftAsync(_db, request.DraftInterPostingMasterId, rows, cancellationToken);
        return rows;
    }
}
