using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.LeaveInfo;

namespace Handler.LeaveInfo
{
	public class DeleteLeaveInfoHandler : IRequestHandler<DeleteLeaveInfo, ResultViewModel>
	{
		private readonly ILeaveInfo ileaveinfo;
		public DeleteLeaveInfoHandler(ILeaveInfo _ileaveinfo)
		{
			ileaveinfo = _ileaveinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteLeaveInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ileaveinfo.DeleteAsync(x=> x.EmployeeId == request.EmployeeId & x.LeaveId == request.LeaveId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
