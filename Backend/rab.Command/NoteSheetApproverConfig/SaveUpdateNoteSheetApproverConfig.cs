using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.NoteSheetApproverConfig
{
	public record SaveUpdateNoteSheetApproverConfig(
		Expression<Func<rab.Models.NoteSheetApproverConfig, bool>> expression,
		rab.Models.NoteSheetApproverConfig Model
	) : IRequest<ResultViewModel>;
}
