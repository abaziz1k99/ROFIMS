using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.RankConfirmationInfo;

namespace Handler.RankConfirmationInfo
{
	public class GetRankConfirmationInfoOnKeysHandler : IRequestHandler<GetRankConfirmationInfoOnKeys, IQueryable<rab.Models.RankConfirmationInfo>>
	{
		private readonly IRankConfirmationInfo irankconfirmationinfo;
		public GetRankConfirmationInfoOnKeysHandler(IRankConfirmationInfo _irankconfirmationinfo)
		{
			irankconfirmationinfo = _irankconfirmationinfo;
		}
		public async Task<IQueryable<rab.Models.RankConfirmationInfo>> Handle(GetRankConfirmationInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irankconfirmationinfo.FindByConditionAsync(x=> x.EmployeeId == request.EmployeeId & x.RankConfirmId == request.RankConfirmId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
