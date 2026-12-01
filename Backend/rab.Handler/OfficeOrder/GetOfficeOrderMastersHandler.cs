using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.OfficeOrder;
using ViewModels;

namespace Handler.OfficeOrder;

public class GetOfficeOrderMastersHandler : IRequestHandler<GetOfficeOrderMastersRequest, List<GeneralNotesheetOfficeOrderDto>>
{
    private readonly IOfficeOrderService _service;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;

    public GetOfficeOrderMastersHandler(IOfficeOrderService service, IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery)
    {
        _service = service;
        _memberTypeAccessQuery = memberTypeAccessQuery;
    }

    public async Task<List<GeneralNotesheetOfficeOrderDto>> Handle(GetOfficeOrderMastersRequest request, CancellationToken cancellationToken)
    {
        var list = await _service.GetGeneralNotesheetOfficeOrdersAsync(cancellationToken);

        // Server-side member-type access scope (fresh per request → realtime). Untagged orders stay visible.
        if (string.IsNullOrWhiteSpace(request.CurrentUserId))
            return list;

        var allowedIds = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);
        var allowed = allowedIds != null ? new HashSet<int>(allowedIds) : new HashSet<int>();
        return list.Where(o => IsMemberTypeVisible(o.EmployeeTypeIds, allowed)).ToList();
    }

    /// <summary>Untagged orders are visible to all; tagged ones need at least one allowed member type.</summary>
    private static bool IsMemberTypeVisible(string employeeTypeIds, HashSet<int> allowed)
    {
        if (string.IsNullOrWhiteSpace(employeeTypeIds)) return true;
        foreach (var part in employeeTypeIds.Split(','))
            if (int.TryParse(part.Trim(), out var id) && allowed.Contains(id))
                return true;
        return false;
    }
}
