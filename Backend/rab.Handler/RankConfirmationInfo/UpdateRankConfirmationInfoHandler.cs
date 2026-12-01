using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RankConfirmationInfo;

namespace Handler.RankConfirmationInfo
{
	public class UpdateRankConfirmationInfoHandler : IRequestHandler<UpdateRankConfirmationInfo, ResultViewModel>
	{
		private readonly IRankConfirmationInfo irankconfirmationinfo;
		public UpdateRankConfirmationInfoHandler(IRankConfirmationInfo _irankconfirmationinfo)
		{
			irankconfirmationinfo = _irankconfirmationinfo;
		}
		public async Task<ResultViewModel> Handle(UpdateRankConfirmationInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irankconfirmationinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
