using System;
using ViewModels;
using MediatR;

namespace Commands.NoteSheetStyleConfig
{
	public record SaveUpdateNoteSheetStyleConfig(
		rab.Models.NoteSheetStyleConfig Model,
		string UserId
	) : IRequest<ResultViewModel>;
}
