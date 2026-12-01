using MediatR;
using System.Linq;

namespace Queries.NoteSheetTemplate
{
    public record GetAllNoteSheetTemplate() : IRequest<IQueryable<rab.Models.NoteSheetTemplate>>;
}
