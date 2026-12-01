using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.Posting;
using ViewModels;

namespace Handler.Posting;

public class GetPostingOrderByIdHandler : IRequestHandler<GetPostingOrderByIdRequest, PostingOrderMasterWithDetailsDto>
{
    private readonly IPostingOrderService _service;

    public GetPostingOrderByIdHandler(IPostingOrderService service)
    {
        _service = service;
    }

    public async Task<PostingOrderMasterWithDetailsDto> Handle(GetPostingOrderByIdRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetPostingOrderByIdAsync(request.Id, cancellationToken);
    }
}
