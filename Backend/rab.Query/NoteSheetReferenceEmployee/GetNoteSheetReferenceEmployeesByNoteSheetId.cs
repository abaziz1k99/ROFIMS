using rab.Models;
using MediatR;

namespace Queries.NoteSheetReferenceEmployee
{
    public record GetNoteSheetReferenceEmployeesByNoteSheetId(int NoteSheetId) : IRequest<IQueryable<rab.Models.NoteSheetReferenceEmployee>>;
}
