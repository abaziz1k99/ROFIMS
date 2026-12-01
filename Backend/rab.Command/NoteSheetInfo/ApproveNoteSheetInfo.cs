using MediatR;
using ViewModels;

namespace Commands.NoteSheetInfo
{
    public record ApproveNoteSheetInfo(int NoteSheetId, int EmployeeId, string Remark, string LastUpdatedBy) : IRequest<ResultViewModel>;
}
