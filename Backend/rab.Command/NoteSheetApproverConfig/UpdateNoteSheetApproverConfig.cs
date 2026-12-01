using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.NoteSheetApproverConfig
{
	public record UpdateNoteSheetApproverConfig(rab.Models.NoteSheetApproverConfig Model) : IRequest<ResultViewModel>;
}
