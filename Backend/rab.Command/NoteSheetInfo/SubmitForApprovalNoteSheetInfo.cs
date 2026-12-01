using MediatR;
using ViewModels;

namespace Commands.NoteSheetInfo
{
    public record SubmitForApprovalNoteSheetInfo(int NoteSheetId, string LastUpdatedBy) : IRequest<ResultViewModel>;
}
