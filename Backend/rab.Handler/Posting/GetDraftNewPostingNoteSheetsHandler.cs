using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.Posting;
using ViewModels;

namespace Handler.Posting;

public class GetDraftNewPostingNoteSheetsHandler : IRequestHandler<GetDraftNewPostingNoteSheetsRequest, List<DraftPostingNoteSheetDto>>
{
    private readonly IDraftPostingService _service;

    public GetDraftNewPostingNoteSheetsHandler(IDraftPostingService service)
    {
        _service = service;
    }

    public async Task<List<DraftPostingNoteSheetDto>> Handle(GetDraftNewPostingNoteSheetsRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetDraftNewPostingNoteSheetsAsync(request.PostingType, request.Status, cancellationToken);
    }
}
