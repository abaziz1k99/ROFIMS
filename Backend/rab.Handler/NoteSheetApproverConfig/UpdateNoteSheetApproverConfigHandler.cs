using rab.Models;
using System;
using System.Linq;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using ViewModels;
using Commands.NoteSheetApproverConfig;

namespace Handler.NoteSheetApproverConfig
{
	public class UpdateNoteSheetApproverConfigHandler : IRequestHandler<UpdateNoteSheetApproverConfig, ResultViewModel>
	{
		private readonly Entity _db;
		public UpdateNoteSheetApproverConfigHandler(Entity db)
		{
			_db = db;
		}
		public async Task<ResultViewModel> Handle(UpdateNoteSheetApproverConfig request, CancellationToken cancellationToken)
		{
			try
			{
				var model = request.Model;
				var existing = await _db.NoteSheetApproverConfig
					.Include(c => c.Details)
					.FirstOrDefaultAsync(c => c.ConfigId == model.ConfigId, cancellationToken);

				if (existing == null)
					return new ResultViewModel { StatusCode = 404, Description = "Config not found." };

				existing.NoteSheetType = model.NoteSheetType;
				existing.Status = model.Status;
				existing.LastUpdatedBy = model.LastUpdatedBy;
				existing.Lastupdate = DateTimeOffset.UtcNow;

				// Remove old details, add new ones
				_db.NoteSheetApproverConfigDetail.RemoveRange(existing.Details);

				if (model.Details != null)
				{
					foreach (var d in model.Details)
					{
						existing.Details.Add(new NoteSheetApproverConfigDetail
						{
							ConfigId = existing.ConfigId,
							RoleType = d.RoleType,
							EmployeeId = d.EmployeeId
						});
					}
				}

				await _db.SaveChangesAsync(cancellationToken);
				return new ResultViewModel { StatusCode = 200, Description = "Updated successfully." };
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
