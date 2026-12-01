using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.MOServHistory;

namespace Handler.MOServHistory
{
	public class InsertMOServHistoryHandler : IRequestHandler<InsertMOServHistory, ResultViewModel>
	{
		private readonly IMOServHistory imoservhistory;
		public InsertMOServHistoryHandler(IMOServHistory _imoservhistory)
		{
			imoservhistory = _imoservhistory;
		}
		public async Task<ResultViewModel> Handle(InsertMOServHistory request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imoservhistory.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
