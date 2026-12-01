using MediatR;
using System.Linq.Expressions;namespace Queries.NoteSheetInfo
{

	public record GetNoteSheetInfoOnKeys(Int32 NoteSheetId): IRequest<IQueryable<rab.Models.NoteSheetInfo>>;

}
