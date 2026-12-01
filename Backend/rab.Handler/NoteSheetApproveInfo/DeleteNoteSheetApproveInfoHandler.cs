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
	public class DeleteNoteSheetApproveInfoHandler : IRequestHandler<DeleteNoteSheetApproveInfo, ResultViewModel>
	{
		private readonly INoteSheetApproveInfo inotesheetapproveinfo;
		public DeleteNoteSheetApproveInfoHandler(INoteSheetApproveInfo _inotesheetapproveinfo)
		{
			inotesheetapproveinfo = _inotesheetapproveinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteNoteSheetApproveInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inotesheetapproveinfo.DeleteAsync(x=> x.NoteSheetApproveId == request.NoteSheetApproveId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
