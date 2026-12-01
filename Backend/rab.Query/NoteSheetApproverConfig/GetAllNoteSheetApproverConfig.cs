using MediatR;

namespace Queries.NoteSheetApproverConfig
{
	public record GetAllNoteSheetApproverConfig() : IRequest<IQueryable<rab.Models.NoteSheetApproverConfig>>;
}
