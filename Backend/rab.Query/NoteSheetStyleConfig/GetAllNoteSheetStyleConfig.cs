using MediatR;

namespace Queries.NoteSheetStyleConfig
{
	public record GetAllNoteSheetStyleConfig() : IRequest<IQueryable<rab.Models.NoteSheetStyleConfig>>;
}
