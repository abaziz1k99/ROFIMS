using MediatR;
using System.Linq;

namespace Queries.NoteSheetTemplate
{
    public record GetNoteSheetTemplateOnKeys(Int32 NoteSheetTemplateId) : IRequest<IQueryable<rab.Models.NoteSheetTemplate>>;
}
