using ViewModels;
using MediatR;

namespace Commands.NoteSheetReferenceEmployee
{
    public record DeleteNoteSheetReferenceEmployee(int Id) : IRequest<ResultViewModel>;
}
