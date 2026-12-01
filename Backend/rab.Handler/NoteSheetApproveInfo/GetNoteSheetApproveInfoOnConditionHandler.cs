using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.NoteSheetApproveInfo;

namespace Handler.NoteSheetApproveInfo
{
	public class GetNoteSheetApproveInfoOnConditionHandler : IRequestHandler<GetNoteSheetApproveInfoOnCondition, IQueryable<rab.Models.NoteSheetApproveInfo>>
	{
		private readonly INoteSheetApproveInfo inotesheetapproveinfo;
		public GetNoteSheetApproveInfoOnConditionHandler(INoteSheetApproveInfo _inotesheetapproveinfo)
		{
			inotesheetapproveinfo = _inotesheetapproveinfo;
		}
		public async Task<IQueryable<rab.Models.NoteSheetApproveInfo>> Handle(GetNoteSheetApproveInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inotesheetapproveinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
