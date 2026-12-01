using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using Queries.NoteSheetStyleConfig;

namespace Handler.NoteSheetStyleConfig
{
	public class GetNoteSheetStyleConfigByTypeHandler : IRequestHandler<GetNoteSheetStyleConfigByType, rab.Models.NoteSheetStyleConfig>
	{
		private readonly INoteSheetStyleConfig _repo;
		public GetNoteSheetStyleConfigByTypeHandler(INoteSheetStyleConfig repo)
		{
			_repo = repo;
		}
		public async Task<rab.Models.NoteSheetStyleConfig> Handle(GetNoteSheetStyleConfigByType request, CancellationToken cancellationToken)
		{
			// The note sheet's own style wins over its type default.
			var noteSheetId = request.NoteSheetId;
			if (noteSheetId > 0)
			{
				var own = (await _repo.FindByConditionAsync(x => x.NoteSheetId == noteSheetId && x.Status)).FirstOrDefault();
				if (own != null) return own;
			}

			var rows = await _repo.FindByConditionAsync(x => x.NoteSheetType == request.NoteSheetType && x.NoteSheetId == null && x.Status);
			return rows.FirstOrDefault() ?? NoteSheetStyleConfigDefaults.Create(request.NoteSheetType);
		}
	}
}
