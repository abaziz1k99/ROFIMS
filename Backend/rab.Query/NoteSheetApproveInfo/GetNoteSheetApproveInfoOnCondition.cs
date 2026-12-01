using MediatR;
using System.Linq.Expressions;namespace Queries.NoteSheetApproveInfo
{

	public record GetNoteSheetApproveInfoOnCondition(Expression<Func<rab.Models.NoteSheetApproveInfo, bool>> expression): IRequest<IQueryable<rab.Models.NoteSheetApproveInfo>>;

}
