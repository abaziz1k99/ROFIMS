using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Queries.Posting;
using rab.Models;

namespace Handler.Posting;

public class GetDraftPostingEmployeesHandler : IRequestHandler<GetDraftPostingEmployeesRequest, List<VwDraftPostingWithEmployees>>
{
    private readonly Entity _db;

    public GetDraftPostingEmployeesHandler(Entity db) => _db = db;

    public async Task<List<VwDraftPostingWithEmployees>> Handle(GetDraftPostingEmployeesRequest request, CancellationToken cancellationToken)
    {
        if (_db.OrganizationScopeRestricted && !await _db.DraftPostingMaster.AnyAsync(m => m.Id == request.DraftPostingMasterId, cancellationToken)) return new();
        var param = new SqlParameter("@DraftPostingMasterId", request.DraftPostingMasterId);

        return await _db.VwDraftPostingWithEmployees
            .FromSqlRaw("EXEC [dbo].[sp_GetDraftPostingEmployees] @DraftPostingMasterId", param)
            // EXEC cannot be composed with EF filters; the whole parent document was checked above.
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
