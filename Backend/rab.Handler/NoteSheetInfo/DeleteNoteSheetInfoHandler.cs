using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.NoteSheetInfo;

namespace Handler.NoteSheetInfo
{
	public class DeleteNoteSheetInfoHandler : IRequestHandler<DeleteNoteSheetInfo, ResultViewModel>
	{
		private readonly INoteSheetInfo inotesheetinfo;
		public DeleteNoteSheetInfoHandler(INoteSheetInfo _inotesheetinfo)
		{
			inotesheetinfo = _inotesheetinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteNoteSheetInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inotesheetinfo.DeleteAsync(x=> x.NoteSheetId == request.NoteSheetId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
