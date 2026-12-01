using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.PresentStatusInfo;

namespace Handler.PresentStatusInfo
{
	public class GetPresentStatusInfoOnConditionHandler : IRequestHandler<GetPresentStatusInfoOnCondition, IQueryable<rab.Models.PresentStatusInfo>>
	{
		private readonly IPresentStatusInfo ipresentstatusinfo;
		public GetPresentStatusInfoOnConditionHandler(IPresentStatusInfo _ipresentstatusinfo)
		{
			ipresentstatusinfo = _ipresentstatusinfo;
		}
		public async Task<IQueryable<rab.Models.PresentStatusInfo>> Handle(GetPresentStatusInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipresentstatusinfo.FindByConditionAsync(request.expression);
				// Newest first: order by primary key descending (latest record on top).
				return data.OrderByDescending(x => x.PresentStatusID);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
