using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.NoteSheetNumberConfig
{
	public record UpdateNoteSheetNumberConfig(rab.Models.NoteSheetNumberConfig Model) : IRequest<ResultViewModel>;
}
