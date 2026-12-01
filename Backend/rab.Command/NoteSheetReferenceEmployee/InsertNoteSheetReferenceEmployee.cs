using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.NoteSheetReferenceEmployee
{
    public record InsertNoteSheetReferenceEmployee(rab.Models.NoteSheetReferenceEmployee Model) : IRequest<ResultViewModel>;
}
