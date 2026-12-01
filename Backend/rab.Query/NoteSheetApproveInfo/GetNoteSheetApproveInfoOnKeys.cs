using MediatR;
using System.Linq.Expressions;namespace Queries.NoteSheetApproveInfo
{

	public record GetNoteSheetApproveInfoOnKeys(Int32 NoteSheetApproveId): IRequest<IQueryable<rab.Models.NoteSheetApproveInfo>>;

}
