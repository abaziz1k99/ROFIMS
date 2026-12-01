using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.PresentStatusInfo;

namespace Handler.PresentStatusInfo
{
	public class GetPresentStatusInfoOnKeysHandler : IRequestHandler<GetPresentStatusInfoOnKeys, IQueryable<rab.Models.PresentStatusInfo>>
	{
		private readonly IPresentStatusInfo ipresentstatusinfo;
		public GetPresentStatusInfoOnKeysHandler(IPresentStatusInfo _ipresentstatusinfo)
		{
			ipresentstatusinfo = _ipresentstatusinfo;
		}
		public async Task<IQueryable<rab.Models.PresentStatusInfo>> Handle(GetPresentStatusInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipresentstatusinfo.FindByConditionAsync(x=> x.PresentStatusID == request.PresentStatusID & x.EmployeeID == request.EmployeeID);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
