using  rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.NoteSheetInfo;

namespace Handler.NoteSheetInfo
{
	public class GetAllNoteSheetInfoHandler : IRequestHandler<GetAllNoteSheetInfo, IQueryable<rab.Models.NoteSheetInfo>>
	{
		private readonly INoteSheetInfo inotesheetinfo;
		public GetAllNoteSheetInfoHandler(INoteSheetInfo _inotesheetinfo)
		{
			inotesheetinfo = _inotesheetinfo;
		}
		public async Task<IQueryable<rab.Models.NoteSheetInfo>> Handle(GetAllNoteSheetInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inotesheetinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
