using MediatR;
using ViewModels;

namespace Queries.Posting;

public record GetDraftNewPostingNoteSheetsRequest(string PostingType, string Status = null) : IRequest<List<DraftPostingNoteSheetDto>>;
