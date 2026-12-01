using Interfaces;
using MediatR;
using Queries.MovementInfo;
using rab.Models;
using ViewModels;

namespace Handler.MovementInfo;

public class GetMovementInfoPaginatedFilteredHandler
    : IRequestHandler<GetMovementInfoPaginatedFiltered, (List<rab.Models.MovementInfo> Items, int TotalCount)>
{
    private readonly IMovementInfo _repo;
    private readonly Entity _db;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;

    public GetMovementInfoPaginatedFilteredHandler(
        IMovementInfo repo,
        Entity db,
        IIdentityUserRabUnitAccessQuery rabAccessQuery)
    {
        _repo = repo;
        _db = db;
        _rabAccessQuery = rabAccessQuery;
    }

    public async Task<(List<rab.Models.MovementInfo> Items, int TotalCount)> Handle(
        GetMovementInfoPaginatedFiltered request,
        CancellationToken cancellationToken)
    {
        var pg = request.Pagination;

        // Access scope: show only movements issued by a unit inside the caller's
        // scope (MovementInfo.CurrentUnitId — the source/issuing unit). An empty
        // scoping set (user has no access rows) means full access → no restriction.
        // CurrentUnitId is unit-level, so GetScopingUnitIdsAsync (top-level units)
        // is the right match — see IdentityUserRabUnitAccessQuery.GetScopingUnitIdsAsync.
        List<int> allowedUnitIds = null;
        if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
        {
            var scopeUnits = await _rabAccessQuery.GetScopingUnitIdsAsync(request.CurrentUserId);
            allowedUnitIds = scopeUnits.Count == 0 ? null : scopeUnits;
        }

        var (items, totalCount) = await _repo.GetPaginatedFilteredAsync(
            request.Filter ?? new MovementInfoFilterRequest(),
            pg.page_no,
            pg.row_per_page,
            cancellationToken,
            allowedUnitIds);

        // Hydrate the transient EmployeeIds JSON from the normalized junction.
        await MovementMembershipSideEffects.HydrateEmployeeIdsAsync(_db, items, cancellationToken);
        return (items, totalCount);
    }
}
