using System;
using System.Linq.Expressions;
using MediatR;

namespace Queries.NoteSheetNumberConfig
{
	public record GetNoteSheetNumberConfigOnCondition(
		Expression<Func<rab.Models.NoteSheetNumberConfig, bool>> expression
	) : IRequest<IQueryable<rab.Models.NoteSheetNumberConfig>>;
}
