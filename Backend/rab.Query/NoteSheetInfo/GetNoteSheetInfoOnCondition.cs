using MediatR;
using System.Linq.Expressions;namespace Queries.NoteSheetInfo
{

	public record GetNoteSheetInfoOnCondition(Expression<Func<rab.Models.NoteSheetInfo, bool>> expression): IRequest<IQueryable<rab.Models.NoteSheetInfo>>;

}
