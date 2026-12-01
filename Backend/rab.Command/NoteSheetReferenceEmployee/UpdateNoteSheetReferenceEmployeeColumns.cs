using ViewModels;
using MediatR;

namespace Commands.NoteSheetReferenceEmployee
{
    /// <summary>
    /// Replaces only the "columns" part (labels, order, widths) of every member's InformationJson
    /// for a note sheet. Member values and the member list itself are left untouched.
    /// </summary>
    public record UpdateNoteSheetReferenceEmployeeColumns(
        int NoteSheetId,
        string ColumnsJson,
        string UpdatedBy
    ) : IRequest<ResultViewModel>;
}
