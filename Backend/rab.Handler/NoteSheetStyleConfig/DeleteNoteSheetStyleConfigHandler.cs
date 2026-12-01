using System;
using System.Linq.Expressions;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.NoteSheetStyleConfig;

namespace Handler.NoteSheetStyleConfig
{
	public class DeleteNoteSheetStyleConfigHandler : IRequestHandler<DeleteNoteSheetStyleConfig, ResultViewModel>
	{
		private readonly INoteSheetStyleConfig _repo;
		public DeleteNoteSheetStyleConfigHandler(INoteSheetStyleConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(DeleteNoteSheetStyleConfig request, CancellationToken cancellationToken)
		{
			// Note sheet given: only its own row. Otherwise: the type default only — the
			// note sheets' own styles of that type are left alone.
			var noteSheetId = request.NoteSheetId > 0 ? request.NoteSheetId : null;
			Expression<Func<rab.Models.NoteSheetStyleConfig, bool>> match = noteSheetId != null
				? x => x.NoteSheetId == noteSheetId
				: x => x.NoteSheetType == request.NoteSheetType && x.NoteSheetId == null;

			var existing = await _repo.FindByConditionAsync(match);
			if (!existing.Any())
				return new ResultViewModel { StatusCode = 200, Description = "Style is already at defaults." };

			return await _repo.DeleteAsync(match);
		}
	}
}
