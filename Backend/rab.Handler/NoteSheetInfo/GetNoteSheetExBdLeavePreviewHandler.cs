using Interfaces;
using MediatR;
using Queries.NoteSheetInfo;
using rab.Models;

namespace Handler.NoteSheetInfo;

public class GetNoteSheetExBdLeavePreviewHandler : IRequestHandler<GetNoteSheetExBdLeavePreview, NoteSheetExBdLeavePreview>
{
    private readonly INoteSheetExBdLeavePreviewQuery _query;

    public GetNoteSheetExBdLeavePreviewHandler(INoteSheetExBdLeavePreviewQuery query)
    {
        _query = query;
    }

    public async Task<NoteSheetExBdLeavePreview> Handle(GetNoteSheetExBdLeavePreview request, CancellationToken cancellationToken)
    {
        return await _query.GetByNoteSheetIdAsync(request.NoteSheetId, cancellationToken);
    }
}
