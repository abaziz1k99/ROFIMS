using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.Posting;
using ViewModels;

namespace Handler.Posting;

public class GetDraftNewPostingListsHandler : IRequestHandler<GetDraftNewPostingListsRequest, List<DraftPostingListDto>>
{
    private readonly IDraftPostingService _service;

    public GetDraftNewPostingListsHandler(IDraftPostingService service)
    {
        _service = service;
    }

    public async Task<List<DraftPostingListDto>> Handle(GetDraftNewPostingListsRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetDraftNewPostingListsAsync(cancellationToken);
    }
}
