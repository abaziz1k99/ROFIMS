using  rab.Models;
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
	public class GetAllLeaveInfoHandler : IRequestHandler<GetAllLeaveInfo, IQueryable<rab.Models.LeaveInfo>>
	{
		private readonly ILeaveInfo ileaveinfo;
		public GetAllLeaveInfoHandler(ILeaveInfo _ileaveinfo)
		{
			ileaveinfo = _ileaveinfo;
		}
		public async Task<IQueryable<rab.Models.LeaveInfo>> Handle(GetAllLeaveInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ileaveinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
