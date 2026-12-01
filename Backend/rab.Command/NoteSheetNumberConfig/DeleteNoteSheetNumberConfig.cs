using ViewModels;
using MediatR;

namespace Commands.NoteSheetNumberConfig
{
	public record DeleteNoteSheetNumberConfig(int ConfigId) : IRequest<ResultViewModel>;
}
