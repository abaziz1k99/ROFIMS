using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.NoteSheetApproveInfo;

namespace Handler.NoteSheetApproveInfo
{
	public class InsertNoteSheetApproveInfoHandler : IRequestHandler<InsertNoteSheetApproveInfo, ResultViewModel>
	{
		private readonly INoteSheetApproveInfo inotesheetapproveinfo;
		public InsertNoteSheetApproveInfoHandler(INoteSheetApproveInfo _inotesheetapproveinfo)
		{
			inotesheetapproveinfo = _inotesheetapproveinfo;
		}
		public async Task<ResultViewModel> Handle(InsertNoteSheetApproveInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inotesheetapproveinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
