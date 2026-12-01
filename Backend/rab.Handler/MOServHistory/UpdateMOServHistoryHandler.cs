using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.MOServHistory;

namespace Handler.MOServHistory
{
	public class UpdateMOServHistoryHandler : IRequestHandler<UpdateMOServHistory, ResultViewModel>
	{
		private readonly IMOServHistory imoservhistory;
		public UpdateMOServHistoryHandler(IMOServHistory _imoservhistory)
		{
			imoservhistory = _imoservhistory;
		}
		public async Task<ResultViewModel> Handle(UpdateMOServHistory request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imoservhistory.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
