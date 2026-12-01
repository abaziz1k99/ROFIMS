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
	public class DeleteRankConfirmationInfoHandler : IRequestHandler<DeleteRankConfirmationInfo, ResultViewModel>
	{
		private readonly IRankConfirmationInfo irankconfirmationinfo;
		public DeleteRankConfirmationInfoHandler(IRankConfirmationInfo _irankconfirmationinfo)
		{
			irankconfirmationinfo = _irankconfirmationinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteRankConfirmationInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irankconfirmationinfo.DeleteAsync(x=> x.EmployeeId == request.EmployeeId & x.RankConfirmId == request.RankConfirmId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
