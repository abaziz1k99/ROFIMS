using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.Posting;
using rab.Models;

namespace Handler.Posting;

public class GetPostingOrderEmployeesHandler : IRequestHandler<GetPostingOrderEmployeesRequest, List<VwNewPostingOrderWithEmployees>>
{
    private readonly IPostingOrderService _service;

    public GetPostingOrderEmployeesHandler(IPostingOrderService service)
    {
        _service = service;
    }

    public async Task<List<VwNewPostingOrderWithEmployees>> Handle(GetPostingOrderEmployeesRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetPostingOrderEmployeesAsync(request.PostingOrderMasterId, cancellationToken);
    }
}
