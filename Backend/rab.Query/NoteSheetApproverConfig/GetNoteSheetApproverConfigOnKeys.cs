using MediatR;

namespace Queries.NoteSheetApproverConfig
{
	public record GetNoteSheetApproverConfigOnKeys(int ConfigId) : IRequest<IQueryable<rab.Models.NoteSheetApproverConfig>>;
}
