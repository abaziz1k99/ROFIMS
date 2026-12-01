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
	public class GetAllNoteSheetApproverConfigHandler : IRequestHandler<GetAllNoteSheetApproverConfig, IQueryable<rab.Models.NoteSheetApproverConfig>>
	{
		private readonly Entity _db;
		public GetAllNoteSheetApproverConfigHandler(Entity db)
		{
			_db = db;
		}
		public async Task<IQueryable<rab.Models.NoteSheetApproverConfig>> Handle(GetAllNoteSheetApproverConfig request, CancellationToken cancellationToken)
		{
			try
			{
				return _db.NoteSheetApproverConfig.Include(c => c.Details).AsNoTracking();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
