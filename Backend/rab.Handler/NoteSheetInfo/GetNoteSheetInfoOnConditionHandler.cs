using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.NoteSheetInfo;

namespace Handler.NoteSheetInfo
{
	public class GetNoteSheetInfoOnConditionHandler : IRequestHandler<GetNoteSheetInfoOnCondition, IQueryable<rab.Models.NoteSheetInfo>>
	{
		private readonly INoteSheetInfo inotesheetinfo;
		public GetNoteSheetInfoOnConditionHandler(INoteSheetInfo _inotesheetinfo)
		{
			inotesheetinfo = _inotesheetinfo;
		}
		public async Task<IQueryable<rab.Models.NoteSheetInfo>> Handle(GetNoteSheetInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inotesheetinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
