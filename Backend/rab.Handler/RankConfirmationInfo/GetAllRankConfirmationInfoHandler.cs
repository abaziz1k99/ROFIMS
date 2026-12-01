using  rab.Models;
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
	public class GetAllRankConfirmationInfoHandler : IRequestHandler<GetAllRankConfirmationInfo, IQueryable<rab.Models.RankConfirmationInfo>>
	{
		private readonly IRankConfirmationInfo irankconfirmationinfo;
		public GetAllRankConfirmationInfoHandler(IRankConfirmationInfo _irankconfirmationinfo)
		{
			irankconfirmationinfo = _irankconfirmationinfo;
		}
		public async Task<IQueryable<rab.Models.RankConfirmationInfo>> Handle(GetAllRankConfirmationInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irankconfirmationinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
