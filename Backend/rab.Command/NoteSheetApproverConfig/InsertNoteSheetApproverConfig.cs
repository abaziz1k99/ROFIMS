using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.NoteSheetApproverConfig
{
	public record InsertNoteSheetApproverConfig(rab.Models.NoteSheetApproverConfig Model) : IRequest<ResultViewModel>;
}
