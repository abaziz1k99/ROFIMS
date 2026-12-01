using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.OfficeOrder;
using ViewModels;

namespace Handler.OfficeOrder;

public class GetOfficeOrderMembersHandler : IRequestHandler<GetOfficeOrderMembersRequest, List<OfficeOrderMemberDto>>
{
    private readonly IOfficeOrderService _service;

    public GetOfficeOrderMembersHandler(IOfficeOrderService service)
    {
        _service = service;
    }

    public Task<List<OfficeOrderMemberDto>> Handle(GetOfficeOrderMembersRequest request, CancellationToken cancellationToken)
        => _service.GetOfficeOrderMembersAsync(request.OfficeOrderId, cancellationToken);
}
