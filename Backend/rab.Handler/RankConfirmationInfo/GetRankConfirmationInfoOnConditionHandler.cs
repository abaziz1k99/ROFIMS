using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.RankConfirmationInfo;

namespace Handler.RankConfirmationInfo
{
	public class GetRankConfirmationInfoOnConditionHandler : IRequestHandler<GetRankConfirmationInfoOnCondition, IQueryable<rab.Models.RankConfirmationInfo>>
	{
		private readonly IRankConfirmationInfo irankconfirmationinfo;
		public GetRankConfirmationInfoOnConditionHandler(IRankConfirmationInfo _irankconfirmationinfo)
		{
			irankconfirmationinfo = _irankconfirmationinfo;
		}
		public async Task<IQueryable<rab.Models.RankConfirmationInfo>> Handle(GetRankConfirmationInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irankconfirmationinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
