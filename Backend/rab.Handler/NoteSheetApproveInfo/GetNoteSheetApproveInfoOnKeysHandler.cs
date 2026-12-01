using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.NoteSheetApproveInfo;

namespace Handler.NoteSheetApproveInfo
{
	public class GetNoteSheetApproveInfoOnKeysHandler : IRequestHandler<GetNoteSheetApproveInfoOnKeys, IQueryable<rab.Models.NoteSheetApproveInfo>>
	{
		private readonly INoteSheetApproveInfo inotesheetapproveinfo;
		public GetNoteSheetApproveInfoOnKeysHandler(INoteSheetApproveInfo _inotesheetapproveinfo)
		{
			inotesheetapproveinfo = _inotesheetapproveinfo;
		}
		public async Task<IQueryable<rab.Models.NoteSheetApproveInfo>> Handle(GetNoteSheetApproveInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inotesheetapproveinfo.FindByConditionAsync(x=> x.NoteSheetApproveId == request.NoteSheetApproveId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
