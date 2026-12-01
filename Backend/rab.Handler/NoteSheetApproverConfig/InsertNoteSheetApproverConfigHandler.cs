using rab.Models;
using System;
using System.Linq;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using ViewModels;
using Commands.NoteSheetApproverConfig;

namespace Handler.NoteSheetApproverConfig
{
	public class InsertNoteSheetApproverConfigHandler : IRequestHandler<InsertNoteSheetApproverConfig, ResultViewModel>
	{
		private readonly Entity _db;
		public InsertNoteSheetApproverConfigHandler(Entity db)
		{
			_db = db;
		}
		public async Task<ResultViewModel> Handle(InsertNoteSheetApproverConfig request, CancellationToken cancellationToken)
		{
			try
			{
				var model = request.Model;
				model.ConfigId = 0;
				model.CreatedDate = DateTimeOffset.UtcNow;
				model.Lastupdate = DateTimeOffset.UtcNow;

				// Reset detail IDs so EF generates them
				if (model.Details != null)
				{
					foreach (var d in model.Details)
					{
						d.DetailId = 0;
						d.ConfigId = 0;
					}
				}

				_db.NoteSheetApproverConfig.Add(model);
				await _db.SaveChangesAsync(cancellationToken);

				return new ResultViewModel { StatusCode = 200, Description = "Saved successfully." };
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
