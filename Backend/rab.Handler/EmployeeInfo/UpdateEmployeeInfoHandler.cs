using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using ViewModels;
using Commands.EmployeeInfo;

namespace Handler.EmployeeInfo
{
	public class UpdateEmployeeInfoHandler : IRequestHandler<UpdateEmployeeInfo, ResultViewModel>
	{
		private readonly IEmployeeInfo iemployeeinfo;
		private readonly Entity db;
		public UpdateEmployeeInfoHandler(IEmployeeInfo _iemployeeinfo, Entity _db)
		{
			iemployeeinfo = _iemployeeinfo;
			db = _db;
		}
		public async Task<ResultViewModel> Handle(UpdateEmployeeInfo request, CancellationToken cancellationToken)
		{
			try
			{
				// Same identifiers, same race as the insert path — see EmployeeDuplicateGuard.
				var duplicate = await EmployeeDuplicateGuard.FindDuplicateAsync(iemployeeinfo, request.Model);
				if (duplicate != null)
					return duplicate;

				await PreserveUnownedColumnsAsync(request.Model, cancellationToken);

				var data = await iemployeeinfo.UpdateAsync(request.Model);

				// Same as the insert path: name the field when the unique index is what rejected us.
				return await EmployeeDuplicateGuard.DescribeConflictAsync(iemployeeinfo, request.Model, data);
			}
			catch (Exception)
			{
				throw;
			}
		}

		/// <summary>
		/// UpdateAsync writes EVERY column — EF's Update() marks the whole entity modified — so any
		/// field the caller omitted from the request body is written back as NULL. The member-edit
		/// screen posts only what its own form owns, which silently blanked the posting-pipeline
		/// columns: a member sitting on a pending posting order lost IsSendingNotesheetStatus and
		/// reappeared in the supernumerary list as "Send New Posting list" (selectable, not disabled)
		/// the moment anyone edited their basic info.
		///
		/// The columns below belong to dedicated endpoints — SetIsSendingNotesheetStatus /
		/// SetBulkIsSendingNotesheetStatus for the posting pipeline, UploadSignature for the
		/// signature, office order approval for the RTU flag — and no edit form owns them, so the
		/// stored value always wins over the body.
		/// </summary>
		private async Task PreserveUnownedColumnsAsync(rab.Models.EmployeeInfo model, CancellationToken cancellationToken)
		{
			// AsNoTracking + projection: reading the row itself would make EF track it and the
			// subsequent Update(model) would fail on the duplicate key.
			var stored = await db.EmployeeInfo
				.AsNoTracking()
				.Where(e => e.EmployeeID == model.EmployeeID)
				.Select(e => new
				{
					e.IsSendingNotesheetStatus,
					e.SendingRemark,
                    e.SendingRemarkType,
					e.InterPostingRemark,
                    e.InterPostingRemarkType,
					e.Signature,
					e.IsRTU,
					e.RTUDate,
					e.RTUOfficeOrderId
				})
				.FirstOrDefaultAsync(cancellationToken);

			if (stored == null)
				return;

			model.IsSendingNotesheetStatus = stored.IsSendingNotesheetStatus;
			model.SendingRemark            = stored.SendingRemark;
            model.SendingRemarkType        = stored.SendingRemarkType;
			model.InterPostingRemark       = stored.InterPostingRemark;
            model.InterPostingRemarkType   = stored.InterPostingRemarkType;
			model.Signature                = stored.Signature;
			model.IsRTU                    = stored.IsRTU;
			model.RTUDate                  = stored.RTUDate;
			model.RTUOfficeOrderId         = stored.RTUOfficeOrderId;
		}
	}

}
