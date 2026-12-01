using MediatR;
using Interfaces;
using ViewModels;
using Commands.EmployeeInfo;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Handler.EmployeeInfo
{
	public class SaveUpdateEmployeeInfoHandler : IRequestHandler<SaveUpdateEmployeeInfo, ResultViewModel>
	{
		private readonly IEmployeeInfo iemployeeinfo;
		private readonly Entity db;
		public SaveUpdateEmployeeInfoHandler(IEmployeeInfo _iemployeeinfo, Entity _db)
		{
			iemployeeinfo = _iemployeeinfo;
			db = _db;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateEmployeeInfo request, CancellationToken cancellationToken)
		{
			try
			{
				await PreserveRtuAsync(request.Model, cancellationToken);
				var data = await iemployeeinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}

		/// <summary>
		/// SaveUpdateAsync copies every property of the body onto the stored row. The RTU flag is set
		/// only by office order approval and is never cleared, so the stored values always win.
		/// </summary>
		private async Task PreserveRtuAsync(rab.Models.EmployeeInfo model, CancellationToken cancellationToken)
		{
			if (model == null || model.EmployeeID <= 0)
				return;

			var stored = await db.EmployeeInfo
				.AsNoTracking()
				.Where(e => e.EmployeeID == model.EmployeeID)
				.Select(e => new { e.IsRTU, e.RTUDate, e.RTUOfficeOrderId })
				.FirstOrDefaultAsync(cancellationToken);

			if (stored == null)
				return;

			model.IsRTU            = stored.IsRTU;
			model.RTUDate          = stored.RTUDate;
			model.RTUOfficeOrderId = stored.RTUOfficeOrderId;
		}
	}

}
