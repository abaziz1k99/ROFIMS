using MediatR;
using ViewModels;

namespace Commands.PostingReceive;

public record CreatePostingReceiveRecordsRequest(
    int DraftPostingMasterId,
    int? NoteSheetId,
    string CreatedBy,
    string NoteSheetType = rab.Model.Enums.NoteSheetType.NewPosting
) : IRequest<ResultViewModel>;
