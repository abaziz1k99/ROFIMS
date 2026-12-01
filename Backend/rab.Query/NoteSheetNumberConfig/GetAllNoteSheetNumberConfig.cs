using MediatR;

namespace Queries.NoteSheetNumberConfig
{
	public record GetAllNoteSheetNumberConfig() : IRequest<IQueryable<rab.Models.NoteSheetNumberConfig>>;
}
