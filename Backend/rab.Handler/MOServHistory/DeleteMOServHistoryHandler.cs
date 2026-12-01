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
	public class DeleteMOServHistoryHandler : IRequestHandler<DeleteMOServHistory, ResultViewModel>
	{
		private readonly IMOServHistory imoservhistory;
		public DeleteMOServHistoryHandler(IMOServHistory _imoservhistory)
		{
			imoservhistory = _imoservhistory;
		}
		public async Task<ResultViewModel> Handle(DeleteMOServHistory request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imoservhistory.DeleteAsync(x=> x.ServHisID == request.ServHisID);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
