using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.EmployeeInfo;

namespace Handler.EmployeeInfo
{
	public class InsertEmployeeInfoHandler : IRequestHandler<InsertEmployeeInfo, ResultViewModel>
	{
		private readonly IEmployeeInfo iemployeeinfo;
		public InsertEmployeeInfoHandler(IEmployeeInfo _iemployeeinfo)
		{
			iemployeeinfo = _iemployeeinfo;
		}
		public async Task<ResultViewModel> Handle(InsertEmployeeInfo request, CancellationToken cancellationToken)
		{
			try
			{
				// The UI duplicate check is stale by the time Save is pressed — see EmployeeDuplicateGuard.
				var duplicate = await EmployeeDuplicateGuard.FindDuplicateAsync(iemployeeinfo, request.Model);
				if (duplicate != null)
					return duplicate;

				var data = await iemployeeinfo.SaveAsync(request.Model);

				// A 409 here means the unique index rejected the insert — the pre-check passed but
				// another operator's row landed first. Name the field so the UI can flag it.
				return await EmployeeDuplicateGuard.DescribeConflictAsync(iemployeeinfo, request.Model, data);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
