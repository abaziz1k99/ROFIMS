using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.PromotionInfo;

namespace Handler.PromotionInfo
{
	public class GetPromotionInfoOnKeysHandler : IRequestHandler<GetPromotionInfoOnKeys, IQueryable<rab.Models.PromotionInfo>>
	{
		private readonly IPromotionInfo ipromotioninfo;
		public GetPromotionInfoOnKeysHandler(IPromotionInfo _ipromotioninfo)
		{
			ipromotioninfo = _ipromotioninfo;
		}
		public async Task<IQueryable<rab.Models.PromotionInfo>> Handle(GetPromotionInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipromotioninfo.FindByConditionAsync(x=> x.EmployeeID == request.EmployeeID & x.PromotionID == request.PromotionID);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
