using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Commands.MovementInfo;
using rab.Models;
using ViewModels;

namespace Handler.MovementInfo
{
	public class RecordMovementReturnHandler : IRequestHandler<RecordMovementReturn, ResultViewModel>
	{
		private readonly Entity _db;

		public RecordMovementReturnHandler(Entity db) => _db = db;

		public async Task<ResultViewModel> Handle(RecordMovementReturn request, CancellationToken cancellationToken)
		{
			var req = request.Model;

			var row = await _db.MovementInfo
				.FirstOrDefaultAsync(x => x.MovementId == req.MovementId, cancellationToken);

			if (row == null)
			{
				return new ResultViewModel { StatusCode = 404, Description = "Movement not found." };
			}

			row.IsReturned = true;
			row.ReturnDate = req.ReturnDate;
			row.ReturnDetails = req.ReturnDetails;
			row.ReturnRemark = req.ReturnRemark;
			row.ReturnFiles = req.ReturnFiles;
			row.LastUpdatedBy = req.LastUpdatedBy;
			row.Lastupdate = DateTimeOffset.UtcNow;

			await _db.SaveChangesAsync(cancellationToken);

			return new ResultViewModel { StatusCode = 200, Description = "Return recorded successfully." };
		}
	}
}
