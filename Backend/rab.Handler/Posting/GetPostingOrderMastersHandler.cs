using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.Posting;
using ViewModels;

namespace Handler.Posting;

public class GetPostingOrderMastersHandler : IRequestHandler<GetPostingOrderMastersRequest, List<PostingOrderMasterDto>>
{
    private readonly IPostingOrderService _service;

    public GetPostingOrderMastersHandler(IPostingOrderService service)
    {
        _service = service;
    }

    public async Task<List<PostingOrderMasterDto>> Handle(GetPostingOrderMastersRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetPostingOrderMastersAsync(cancellationToken);
    }
}
