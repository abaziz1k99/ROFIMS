using MediatR;
using ViewModels;

namespace Queries.Posting;

public record GetDraftPostingNoteSheetByIdRequest(int Id) : IRequest<DraftPostingNoteSheetDto>;
