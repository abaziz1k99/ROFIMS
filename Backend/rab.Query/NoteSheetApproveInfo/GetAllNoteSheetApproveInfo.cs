using MediatR;
using System.Linq.Expressions;namespace Queries.NoteSheetApproveInfo
{

	public record GetAllNoteSheetApproveInfo(): IRequest<IQueryable<rab.Models.NoteSheetApproveInfo>>;

}
