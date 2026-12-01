using ViewModels;
using MediatR;

namespace Commands.NoteSheetStyleConfig
{
	/// <summary>
	/// Removes a saved style: the note sheet's own row when NoteSheetId is given (it falls back
	/// to the type default), else the type default (the type falls back to the built-in defaults).
	/// </summary>
	public record DeleteNoteSheetStyleConfig(string NoteSheetType, int? NoteSheetId = null) : IRequest<ResultViewModel>;
}
