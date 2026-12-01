using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.NoteSheetNumberConfig
{
	public record SaveUpdateNoteSheetNumberConfig(
		Expression<Func<rab.Models.NoteSheetNumberConfig, bool>> expression,
		rab.Models.NoteSheetNumberConfig Model
	) : IRequest<ResultViewModel>;
}
