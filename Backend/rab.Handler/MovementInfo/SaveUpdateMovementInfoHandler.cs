using MediatR;
using Interfaces;
using ViewModels;
using Commands.MovementInfo;
using rab.Models;

namespace Handler.MovementInfo
{
	public class SaveUpdateMovementInfoHandler : IRequestHandler<SaveUpdateMovementInfo, ResultViewModel>
	{
		private readonly IMovementInfo imovementinfo;
		private readonly Entity _db;
		public SaveUpdateMovementInfoHandler(IMovementInfo _imovementinfo, Entity db)
		{
			imovementinfo = _imovementinfo;
			_db = db;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateMovementInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imovementinfo.SaveUpdateAsync(request.expression,request.Model);

				if (data != null && data.StatusCode >= 200 && data.StatusCode < 300)
				{
					// Resolve the saved id from the persisted entity (insert path sets
					// it on the returned row), falling back to the request model.
					var movementId = (data.Data as rab.Models.MovementInfo)?.MovementId
						?? request.Model.MovementId;

					// Dual-write the normalized membership junction.
					await MovementMembershipSideEffects.SyncMovementEmployeesAsync(
						_db, movementId, request.Model.EmployeeIds, cancellationToken);
				}

				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
