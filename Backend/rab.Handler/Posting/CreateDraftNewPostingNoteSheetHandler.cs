using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.Posting;

public class CreateDraftNewPostingNoteSheetHandler : IRequestHandler<CreateDraftNewPostingNoteSheetRequest, CreateDraftNewPostingNoteSheetResponse>
{
    private readonly IDraftPostingService _service;

    public CreateDraftNewPostingNoteSheetHandler(IDraftPostingService service)
    {
        _service = service;
    }

    public async Task<CreateDraftNewPostingNoteSheetResponse> Handle(CreateDraftNewPostingNoteSheetRequest request, CancellationToken cancellationToken)
    {
        try
        {
            if (request?.DraftListId <= 0)
                return new CreateDraftNewPostingNoteSheetResponse { StatusCode = 400, Description = "Invalid draft list ID." };

            var sheet = await _service.CreateDraftNewPostingNoteSheetFromListAsync(
                request.DraftListId,
                request.PostingType ?? "New",
                request.CreatedBy ?? "User",
                cancellationToken);

            var dto = await _service.GetDraftPostingNoteSheetByIdAsync(sheet.Id, cancellationToken);
            return new CreateDraftNewPostingNoteSheetResponse { StatusCode = 200, Description = "OK", Data = dto };
        }
        catch (InvalidOperationException ex)
        {
            return new CreateDraftNewPostingNoteSheetResponse { StatusCode = 400, Description = ex.Message };
        }
        catch (Exception ex)
        {
            return new CreateDraftNewPostingNoteSheetResponse { StatusCode = 500, Description = ex.Message };
        }
    }
}
