using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RankConfirmationInfo;

namespace Handler.RankConfirmationInfo
{
	public class InsertRankConfirmationInfoHandler : IRequestHandler<InsertRankConfirmationInfo, ResultViewModel>
	{
		private readonly IRankConfirmationInfo irankconfirmationinfo;
		public InsertRankConfirmationInfoHandler(IRankConfirmationInfo _irankconfirmationinfo)
		{
			irankconfirmationinfo = _irankconfirmationinfo;
		}
		public async Task<ResultViewModel> Handle(InsertRankConfirmationInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irankconfirmationinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
