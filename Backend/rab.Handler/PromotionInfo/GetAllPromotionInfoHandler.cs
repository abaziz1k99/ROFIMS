using  rab.Models;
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
	public class GetAllPromotionInfoHandler : IRequestHandler<GetAllPromotionInfo, IQueryable<rab.Models.PromotionInfo>>
	{
		private readonly IPromotionInfo ipromotioninfo;
		public GetAllPromotionInfoHandler(IPromotionInfo _ipromotioninfo)
		{
			ipromotioninfo = _ipromotioninfo;
		}
		public async Task<IQueryable<rab.Models.PromotionInfo>> Handle(GetAllPromotionInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipromotioninfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
