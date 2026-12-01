using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.NoteSheetApproveInfo;

namespace Handler.NoteSheetApproveInfo
{
	public class UpdateNoteSheetApproveInfoHandler : IRequestHandler<UpdateNoteSheetApproveInfo, ResultViewModel>
	{
		private readonly INoteSheetApproveInfo inotesheetapproveinfo;
		public UpdateNoteSheetApproveInfoHandler(INoteSheetApproveInfo _inotesheetapproveinfo)
		{
			inotesheetapproveinfo = _inotesheetapproveinfo;
		}
		public async Task<ResultViewModel> Handle(UpdateNoteSheetApproveInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inotesheetapproveinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
