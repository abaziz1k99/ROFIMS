using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.Posting;
using ViewModels;

namespace Handler.Posting;

public class GetDraftPostingNoteSheetByIdHandler : IRequestHandler<GetDraftPostingNoteSheetByIdRequest, DraftPostingNoteSheetDto>
{
    private readonly IDraftPostingService _service;

    public GetDraftPostingNoteSheetByIdHandler(IDraftPostingService service)
    {
        _service = service;
    }

    public async Task<DraftPostingNoteSheetDto> Handle(GetDraftPostingNoteSheetByIdRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetDraftPostingNoteSheetByIdAsync(request.Id, cancellationToken);
    }
}
