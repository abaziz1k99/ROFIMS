using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.PromotionInfo;

namespace Handler.PromotionInfo
{
	public class GetPromotionInfoOnConditionHandler : IRequestHandler<GetPromotionInfoOnCondition, IQueryable<rab.Models.PromotionInfo>>
	{
		private readonly IPromotionInfo ipromotioninfo;
		public GetPromotionInfoOnConditionHandler(IPromotionInfo _ipromotioninfo)
		{
			ipromotioninfo = _ipromotioninfo;
		}
		public async Task<IQueryable<rab.Models.PromotionInfo>> Handle(GetPromotionInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipromotioninfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
