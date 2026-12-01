using ViewModels;
using MediatR;

namespace Commands.NoteSheetApproverConfig
{
	public record DeleteNoteSheetApproverConfig(int ConfigId) : IRequest<ResultViewModel>;
}
