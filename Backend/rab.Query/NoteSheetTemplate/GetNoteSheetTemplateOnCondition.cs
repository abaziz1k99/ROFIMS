using MediatR;
using System.Linq;
using System.Linq.Expressions;

namespace Queries.NoteSheetTemplate
{
    public record GetNoteSheetTemplateOnCondition(Expression<Func<rab.Models.NoteSheetTemplate, bool>> expression) : IRequest<IQueryable<rab.Models.NoteSheetTemplate>>;
}
