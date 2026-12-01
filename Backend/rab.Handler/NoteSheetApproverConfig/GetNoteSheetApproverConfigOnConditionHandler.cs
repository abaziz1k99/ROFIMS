using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using Queries.NoteSheetApproverConfig;

namespace Handler.NoteSheetApproverConfig
{
	public class GetNoteSheetApproverConfigOnConditionHandler : IRequestHandler<GetNoteSheetApproverConfigOnCondition, IQueryable<rab.Models.NoteSheetApproverConfig>>
	{
		private readonly Entity _db;
		public GetNoteSheetApproverConfigOnConditionHandler(Entity db)
		{
			_db = db;
		}
		public async Task<IQueryable<rab.Models.NoteSheetApproverConfig>> Handle(GetNoteSheetApproverConfigOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				return _db.NoteSheetApproverConfig.Include(c => c.Details).Where(request.expression).AsNoTracking();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
