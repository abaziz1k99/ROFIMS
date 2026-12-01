using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.LeaveInfo;

namespace Handler.LeaveInfo
{
	public class GetLeaveInfoOnKeysHandler : IRequestHandler<GetLeaveInfoOnKeys, IQueryable<rab.Models.LeaveInfo>>
	{
		private readonly ILeaveInfo ileaveinfo;
		public GetLeaveInfoOnKeysHandler(ILeaveInfo _ileaveinfo)
		{
			ileaveinfo = _ileaveinfo;
		}
		public async Task<IQueryable<rab.Models.LeaveInfo>> Handle(GetLeaveInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ileaveinfo.FindByConditionAsync(x=> x.EmployeeId == request.EmployeeId & x.LeaveId == request.LeaveId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
