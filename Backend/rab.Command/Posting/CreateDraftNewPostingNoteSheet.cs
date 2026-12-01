using MediatR;
using ViewModels;

namespace Commands.Posting;

public record CreateDraftNewPostingNoteSheetRequest(
    int DraftListId,
    string PostingType,
    string CreatedBy
) : IRequest<CreateDraftNewPostingNoteSheetResponse>;
