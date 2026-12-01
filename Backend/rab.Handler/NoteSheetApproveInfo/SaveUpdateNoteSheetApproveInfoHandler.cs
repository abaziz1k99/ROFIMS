using MediatR;
using Interfaces;
using ViewModels;
using Commands.NoteSheetApproveInfo;

namespace Handler.NoteSheetApproveInfo
{
	public class SaveUpdateNoteSheetApproveInfoHandler : IRequestHandler<SaveUpdateNoteSheetApproveInfo, ResultViewModel>
	{
		private readonly INoteSheetApproveInfo inotesheetapproveinfo;
		public SaveUpdateNoteSheetApproveInfoHandler(INoteSheetApproveInfo _inotesheetapproveinfo)
		{
			inotesheetapproveinfo = _inotesheetapproveinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateNoteSheetApproveInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inotesheetapproveinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
