using MediatR;
using Interfaces;
using ViewModels;
using Commands.NoteSheetInfo;

namespace Handler.NoteSheetInfo
{
	public class SaveUpdateNoteSheetInfoHandler : IRequestHandler<SaveUpdateNoteSheetInfo, ResultViewModel>
	{
		private readonly INoteSheetInfo inotesheetinfo;
		public SaveUpdateNoteSheetInfoHandler(INoteSheetInfo _inotesheetinfo)
		{
			inotesheetinfo = _inotesheetinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateNoteSheetInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inotesheetinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
