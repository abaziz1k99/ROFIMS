using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.PresentStatusInfo;
using rab.Model.Enums;

namespace Handler.PresentStatusInfo
{
	public class UpdatePresentStatusInfoHandler : IRequestHandler<UpdatePresentStatusInfo, ResultViewModel>
	{
		private readonly IPresentStatusInfo ipresentstatusinfo;
		private readonly IPersonalInfo ipersonalinfo;
		private readonly IEmployeeInfo iemployeeinfo;
		public UpdatePresentStatusInfoHandler(IPresentStatusInfo _ipresentstatusinfo, IPersonalInfo _ipersonalinfo, IEmployeeInfo _iemployeeinfo)
		{
			ipresentstatusinfo = _ipresentstatusinfo;
			ipersonalinfo = _ipersonalinfo;
			iemployeeinfo = _iemployeeinfo;
		}
		public async Task<ResultViewModel> Handle(UpdatePresentStatusInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipresentstatusinfo.UpdateAsync(request.Model);

				// Keep PersonalInfo.PresentStatus aligned with the active record's status type.
				if (data.StatusCode == 200 && request.Model.IsActive)
				{
					// Only one status row may be active per employee. Deactivate
					// every other active row for this employee.
					await DeactivateOtherStatuses(request.Model);

					await SyncPersonalInfoPresentStatus(request.Model);

					// Keep EmployeeInfo.PostingStatus aligned with the active record:
					// ProfileShift -> ExMember; On Duty -> Servings.
					await SyncPostingStatus(request.Model);
				}

				return data;
			}
			catch (Exception)
			{
				throw;
			}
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
