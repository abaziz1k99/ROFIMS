using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.NoteSheetNumberConfig
{
	public record InsertNoteSheetNumberConfig(rab.Models.NoteSheetNumberConfig Model) : IRequest<ResultViewModel>;
}
