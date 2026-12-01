using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.LeaveInfo;

namespace Handler.LeaveInfo
{
	public class GetLeaveInfoOnConditionHandler : IRequestHandler<GetLeaveInfoOnCondition, IQueryable<rab.Models.LeaveInfo>>
	{
		private readonly ILeaveInfo ileaveinfo;
		public GetLeaveInfoOnConditionHandler(ILeaveInfo _ileaveinfo)
		{
			ileaveinfo = _ileaveinfo;
		}
		public async Task<IQueryable<rab.Models.LeaveInfo>> Handle(GetLeaveInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ileaveinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
