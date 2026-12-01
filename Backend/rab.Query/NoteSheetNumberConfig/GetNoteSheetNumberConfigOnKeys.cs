using MediatR;

namespace Queries.NoteSheetNumberConfig
{
	public record GetNoteSheetNumberConfigOnKeys(int ConfigId) : IRequest<IQueryable<rab.Models.NoteSheetNumberConfig>>;
}
