using MediatR;
using System.Linq.Expressions;namespace Queries.NoteSheetInfo
{

	public record GetAllNoteSheetInfo(): IRequest<IQueryable<rab.Models.NoteSheetInfo>>;

}
