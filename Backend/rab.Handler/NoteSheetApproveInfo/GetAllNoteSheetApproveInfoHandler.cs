using  rab.Models;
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
	public class GetAllNoteSheetApproveInfoHandler : IRequestHandler<GetAllNoteSheetApproveInfo, IQueryable<rab.Models.NoteSheetApproveInfo>>
	{
		private readonly INoteSheetApproveInfo inotesheetapproveinfo;
		public GetAllNoteSheetApproveInfoHandler(INoteSheetApproveInfo _inotesheetapproveinfo)
		{
			inotesheetapproveinfo = _inotesheetapproveinfo;
		}
		public async Task<IQueryable<rab.Models.NoteSheetApproveInfo>> Handle(GetAllNoteSheetApproveInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inotesheetapproveinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
