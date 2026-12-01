using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Handler.Scheduling;
using Interfaces;
using rab.Model.Enums;
using ViewModels;
using Commands.PresentStatusInfo;

namespace Handler.PresentStatusInfo
{
	public class InsertPresentStatusInfoHandler : IRequestHandler<InsertPresentStatusInfo, ResultViewModel>
	{
		/// <summary>Bangladesh Standard Time is fixed UTC+6 (no DST).</summary>
		private static readonly TimeSpan DhakaOffset = TimeSpan.FromHours(6);

		private readonly IPresentStatusInfo ipresentstatusinfo;
		private readonly IPersonalInfo ipersonalinfo;
		private readonly IEmployeeInfo iemployeeinfo;
		private readonly IScheduledStatusJobService _scheduler;

		public InsertPresentStatusInfoHandler(
			IPresentStatusInfo _ipresentstatusinfo,
			IPersonalInfo _ipersonalinfo,
			IEmployeeInfo _iemployeeinfo,
			IScheduledStatusJobService scheduler)
		{
			ipresentstatusinfo = _ipresentstatusinfo;
			ipersonalinfo = _ipersonalinfo;
			iemployeeinfo = _iemployeeinfo;
			_scheduler = scheduler;
		}

		public async Task<ResultViewModel> Handle(InsertPresentStatusInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var model = request.Model;

				// A Deceased employee's lifecycle is closed: once a Deceased row exists,
				// reject any further present-status insert for that employee.
				var alreadyDeceased = (await ipresentstatusinfo.FindByConditionAsync(
					p => p.EmployeeID == model.EmployeeID
					  && p.PresentStatusType == PresentStatusType.Deceased)).Any();
				if (alreadyDeceased)
				{
					return new ResultViewModel
					{
						StatusCode = 400,
						Description = "This employee is already marked as Deceased. No further present status can be added."
					};
				}

				// The new status must differ from the employee's current active status -
				// e.g. an already-Absent employee cannot be marked Absent again.
				var currentActive = (await ipresentstatusinfo.FindByConditionAsync(
					p => p.EmployeeID == model.EmployeeID && p.IsActive)).FirstOrDefault();
				if (currentActive != null && currentActive.PresentStatusType == model.PresentStatusType)
				{
					return new ResultViewModel
					{
						StatusCode = 400,
						Description = $"This employee's current status is already '{model.PresentStatusType}'. The same status cannot be added again."
					};
				}

				// Deceased is always an irreversible "Present to Ex Member" event —
				// force the profile shift regardless of what the client sent.
				if (model.PresentStatusType == PresentStatusType.Deceased)
				{
					model.ProfileShift = true;
				}

				// Deferral rule: a RegularPostingOut row whose ReduceFromRABStrength
				// is in the future is saved with IsActive=false and activated on
				// that date via Hangfire. All other status types (or RPO with a
				// past/today trigger) keep the existing immediate behaviour.
				var deferredActivation = ShouldDefer(model);
				if (deferredActivation)
				{
					model.IsActive = false;
				}

				var data = await ipresentstatusinfo.SaveAsync(model);

				if (data.StatusCode == 200)
				{
					if (deferredActivation)
					{
						// Hand off to the scheduler. ReduceFromRABStrength is guaranteed
						// non-null by ShouldDefer; the scheduler converts it to
						// midnight-Dhaka-UTC and enqueues IPresentStatusActivationJob.
						await _scheduler.ScheduleAsync(
							ScheduledStatusJobSourceType.PresentStatus,
							model.PresentStatusID,
							model.ReduceFromRABStrength,
							model.LastUpdatedBy ?? model.CreatedBy ?? "system",
							cancellationToken);
					}
					else if (model.IsActive)
					{
						// Only one status row may be active per employee. Deactivate
						// every other active row now that this one is the current status.
						await DeactivateOtherStatuses(model);

						// Mirror the active status into PersonalInfo.PresentStatus so the
						// personal-info page reflects the current status without joining
						// the history table.
						await SyncPersonalInfoPresentStatus(model);

						// Keep EmployeeInfo.PostingStatus aligned with the active record:
						// ProfileShift -> ExMember; On Duty -> Servings.
						await SyncPostingStatus(model);
					}
				}

				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}

		/// <summary>
		/// True iff this row should be saved as a deferred (inactive) RegularPostingOut
		/// waiting for its ReduceFromRABStrength date in Asia/Dhaka.
		/// </summary>
		private static bool ShouldDefer(rab.Models.PresentStatusInfo model)
		{
			if (model.PresentStatusType != PresentStatusType.RegularPostingOut) return false;
			if (!model.ReduceFromRABStrength.HasValue) return false;

			var todayDhaka = DateOnly.FromDateTime(DateTimeOffset.UtcNow.ToOffset(DhakaOffset).DateTime);
			return model.ReduceFromRABStrength.Value > todayDhaka;
		}

		private async Task DeactivateOtherStatuses(rab.Models.PresentStatusInfo model)
		{
			var others = (await ipresentstatusinfo.FindByConditionAsync(
				p => p.EmployeeID == model.EmployeeID
				  && p.PresentStatusID != model.PresentStatusID
				  && p.IsActive)).ToList();
			foreach (var other in others)
			{
				other.IsActive = false;
				other.LastUpdatedBy = model.LastUpdatedBy;
				other.Lastupdate = DateTimeOffset.UtcNow;
				await ipresentstatusinfo.UpdateAsync(other);
			}
		}

		private async Task SyncPersonalInfoPresentStatus(rab.Models.PresentStatusInfo model)
		{
			var employeeId = model.EmployeeID;
			var personalInfo = (await ipersonalinfo.FindByConditionAsync(p => p.EmployeeID == employeeId)).FirstOrDefault();
			if (personalInfo == null) return;

			personalInfo.PresentStatus = model.PresentStatusType;
			personalInfo.LastUpdatedBy = model.LastUpdatedBy;
			personalInfo.Lastupdate = DateTimeOffset.UtcNow;
			await ipersonalinfo.UpdateAsync(personalInfo);
		}

		/// <summary>
		/// Keep EmployeeInfo.PostingStatus aligned with an active status row:
		/// "Profile Shift (Present to Ex Member)" ticked → ExMember; an On Duty
		/// record → Servings (brings a previously-shifted member back on strength).
		/// All other status types leave posting status untouched.
		/// </summary>
		private async Task SyncPostingStatus(rab.Models.PresentStatusInfo model)
		{
			string target;
			if (model.ProfileShift) target = PostingStatus.ExMember;
			else if (model.PresentStatusType == PresentStatusType.OnDuty) target = PostingStatus.Servings;
			else return;

			var employee = (await iemployeeinfo.FindByConditionAsync(e => e.EmployeeID == model.EmployeeID)).FirstOrDefault();
			if (employee == null || employee.PostingStatus == target) return;

			employee.PostingStatus = target;
			employee.LastUpdatedBy = model.LastUpdatedBy;
			employee.Lastupdate = DateTimeOffset.UtcNow;
			await iemployeeinfo.UpdateAsync(employee);
		}
	}

}
