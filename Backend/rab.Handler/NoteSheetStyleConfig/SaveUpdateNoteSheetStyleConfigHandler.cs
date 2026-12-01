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
	/// <summary>
	/// Upserts the note sheet's own style (by NoteSheetId) or, when NoteSheetId is empty, the
	/// type default (by NoteSheetType), so the preview can save without knowing whether a row
	/// exists yet. Audit fields are set here from the caller's identity, never taken from the
	/// request body.
	/// </summary>
	public class SaveUpdateNoteSheetStyleConfigHandler : IRequestHandler<SaveUpdateNoteSheetStyleConfig, ResultViewModel>
	{
		private readonly INoteSheetStyleConfig _repo;
		public SaveUpdateNoteSheetStyleConfigHandler(INoteSheetStyleConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateNoteSheetStyleConfig request, CancellationToken cancellationToken)
		{
			var model = request.Model;
			var error = NoteSheetStyleConfigDefaults.Validate(model);
			if (error != null)
				return new ResultViewModel { StatusCode = 400, Description = error };

			var userId = string.IsNullOrWhiteSpace(request.UserId) ? "system" : request.UserId;
			var now = DateTimeOffset.UtcNow;

			// 0 / missing = the type default.
			var noteSheetId = model.NoteSheetId > 0 ? model.NoteSheetId : null;
			model.NoteSheetId = noteSheetId;
			Expression<Func<rab.Models.NoteSheetStyleConfig, bool>> match = noteSheetId != null
				? x => x.NoteSheetId == noteSheetId
				: x => x.NoteSheetType == model.NoteSheetType && x.NoteSheetId == null;

			var existing = (await _repo.FindByConditionAsync(match)).FirstOrDefault();
			if (existing != null)
			{
				model.ConfigId = existing.ConfigId;
				model.CreatedBy = existing.CreatedBy;
				model.CreatedDate = existing.CreatedDate;
			}
			else
			{
				model.ConfigId = 0;
				model.CreatedBy = userId;
				model.CreatedDate = now;
			}
			model.LastUpdatedBy = userId;
			model.Lastupdate = now;
			model.Status = true;

			return await _repo.SaveUpdateAsync(match, model);
		}
	}
}
