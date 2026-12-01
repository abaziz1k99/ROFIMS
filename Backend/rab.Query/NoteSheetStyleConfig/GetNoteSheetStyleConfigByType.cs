using MediatR;

namespace Queries.NoteSheetStyleConfig
{
	/// <summary>
	/// Style that applies: the note sheet's own saved row (when NoteSheetId is given and one
	/// exists), else the type's saved default, else the built-in defaults (ConfigId = 0).
	/// </summary>
	public record GetNoteSheetStyleConfigByType(string NoteSheetType, int? NoteSheetId = null) : IRequest<rab.Models.NoteSheetStyleConfig>;
}
