using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Handler.Scheduling;
using Interfaces;
using ViewModels;
using Commands.MovementInfo;

namespace Handler.MovementInfo
{
	public class UpdateMovementInfoHandler : IRequestHandler<UpdateMovementInfo, ResultViewModel>
	{
		private const int MovementTypePermanent = 1;

		private readonly IMovementInfo imovementinfo;
		private readonly IScheduledStatusJobService _scheduler;
		private readonly Entity _db;

		public UpdateMovementInfoHandler(
			IMovementInfo _imovementinfo,
			IScheduledStatusJobService scheduler,
			Entity db)
		{
			imovementinfo = _imovementinfo;
			_scheduler = scheduler;
			_db = db;
		}

		public async Task<ResultViewModel> Handle(UpdateMovementInfo request, CancellationToken cancellationToken)
		{
			try
			{
				// Block the save up-front if any posted-out member already holds an active
				// status of the chosen post-out type (max one RTU / one Regular Posting Out).
				var conflictMsg = await MovementMembershipSideEffects.ValidatePostOutStatusAvailableAsync(
					_db, request.Model, cancellationToken);
				if (conflictMsg != null)
				{
					return new ResultViewModel { StatusCode = 400, Description = conflictMsg };
				}

				var data = await imovementinfo.UpdateAsync(request.Model);

				if (data != null && data.StatusCode >= 200 && data.StatusCode < 300)
				{
					var model = request.Model;

					// Dual-write the normalized membership junction.
					await MovementMembershipSideEffects.SyncMovementEmployeesAsync(
						_db, model.MovementId, model.EmployeeIds, cancellationToken);
					var actor = model.LastUpdatedBy ?? model.CreatedBy;
					var stillEligible = model.MovementType == MovementTypePermanent
						&& model.DestinedMotherUnitId.HasValue;

					if (stillEligible)
					{
						// (Re)schedule — service cancels any prior Hangfire job before
						// scheduling the new one, so a changed Date of Reduce takes effect.
						var triggerDate = model.DateOfReduce ?? model.DateOfRelease;
						await _scheduler.ScheduleAsync(
							ScheduledStatusJobSourceType.Movement,
							model.MovementId,
							triggerDate,
							actor,
							cancellationToken);
					}
					else
					{
						// Movement edited away from Permanent + Mother Unit — cancel any
						// previously-scheduled job. The job itself also re-validates and
						// no-ops, but cancelling keeps the Hangfire queue clean.
						await _scheduler.CancelAsync(
							ScheduledStatusJobSourceType.Movement,
							model.MovementId,
							actor,
							cancellationToken);
					}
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
