using Handler.EmployeeInfo;
using Interfaces;
using MediatR;
using Queries.ExBdLeaveApplication;
using rab.Models;

namespace Handler.ExBdLeaveApplication;

public class GetExBdLeaveApplicationListViewHandler : IRequestHandler<GetExBdLeaveApplicationListView, List<ExBdLeaveApplicationListView>>
{
    private readonly IExBdLeaveApplicationListViewQuery _query;
    private readonly Entity _db;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;

    public GetExBdLeaveApplicationListViewHandler(
        IExBdLeaveApplicationListViewQuery query,
        Entity db,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery,
        IIdentityUserRabUnitAccessQuery rabAccessQuery)
    {
        _query = query;
        _db = db;
        _memberTypeAccessQuery = memberTypeAccessQuery;
        _rabAccessQuery = rabAccessQuery;
    }

    public async Task<List<ExBdLeaveApplicationListView>> Handle(GetExBdLeaveApplicationListView request, CancellationToken cancellationToken)
    {
        // Resolve the applicant-employee access scope ONCE. Empty user id =
        // unrestricted (legacy/internal callers), matching the other list handlers.
        var applyScope = !string.IsNullOrWhiteSpace(request.CurrentUserId);
        List<int> allowedMemberTypeIds = null;
        HashSet<int> allowedEmployeeIds = null;

        if (applyScope)
        {
            var scope = await ApplicantEmployeeScopeResolver.ResolveAsync(
                _db, _memberTypeAccessQuery, _rabAccessQuery, request.CurrentUserId, cancellationToken);

            // Fail-closed: no member-type access → empty list.
            if (scope.NoAccess)
                return new List<ExBdLeaveApplicationListView>();

            allowedMemberTypeIds = scope.AllowedMemberTypeIds;
            allowedEmployeeIds = scope.AllowedEmployeeIds;
        }

        if (!string.IsNullOrEmpty(request.NoteSheetStatus))
            return await _query.GetByNoteSheetStatusAsync(request.NoteSheetStatus, allowedMemberTypeIds, allowedEmployeeIds, applyScope, cancellationToken);

        if (request.FromDate.HasValue && request.ToDate.HasValue)
            return await _query.GetByDateRangeAsync(request.FromDate.Value, request.ToDate.Value, allowedMemberTypeIds, allowedEmployeeIds, applyScope, cancellationToken);

        return await _query.GetAllAsync(allowedMemberTypeIds, allowedEmployeeIds, applyScope, cancellationToken);
    }
}
