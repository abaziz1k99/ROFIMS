using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.OfficeOrder;
using ViewModels;

namespace Handler.OfficeOrder;

public class GetOfficeOrderMemberRowsHandler : IRequestHandler<GetOfficeOrderMemberRowsRequest, OfficeOrderMemberRowsPage>
{
    private readonly IMediator _mediator;
    private readonly IOfficeOrderService _service;

    public GetOfficeOrderMemberRowsHandler(IMediator mediator, IOfficeOrderService service)
    {
        _mediator = mediator;
        _service = service;
    }

    public async Task<OfficeOrderMemberRowsPage> Handle(GetOfficeOrderMemberRowsRequest request, CancellationToken cancellationToken)
    {
        // Same access-scoped order list as GetOfficeOrderMasters; its ids bound the member query.
        var orders = await _mediator.Send(new GetOfficeOrderMastersRequest { CurrentUserId = request.CurrentUserId }, cancellationToken);
        var pg = request.Pagination ?? new Pagination();
        return await _service.GetOfficeOrderMemberRowsPagedAsync(
            orders.Select(o => o.Id).ToList(), request.Filter, pg.page_no, pg.row_per_page, request.IncludeOptions, cancellationToken);
    }
}
