using MediatR;
using ViewModels;

namespace Commands.NoteSheetInfo
{
    public record BackNoteSheetInfo(int NoteSheetId, int EmployeeId, string Remark, string LastUpdatedBy) : IRequest<ResultViewModel>;
}
