using MediatR;
using Interfaces;
using ViewModels;
using Commands.MOServHistory;

namespace Handler.MOServHistory
{
	public class SaveUpdateMOServHistoryHandler : IRequestHandler<SaveUpdateMOServHistory, ResultViewModel>
	{
		private readonly IMOServHistory imoservhistory;
		public SaveUpdateMOServHistoryHandler(IMOServHistory _imoservhistory)
		{
			imoservhistory = _imoservhistory;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateMOServHistory request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imoservhistory.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
