using System;
using System.Linq.Expressions;
using MediatR;

namespace Queries.NoteSheetApproverConfig
{
	public record GetNoteSheetApproverConfigOnCondition(
		Expression<Func<rab.Models.NoteSheetApproverConfig, bool>> expression
	) : IRequest<IQueryable<rab.Models.NoteSheetApproverConfig>>;
}
