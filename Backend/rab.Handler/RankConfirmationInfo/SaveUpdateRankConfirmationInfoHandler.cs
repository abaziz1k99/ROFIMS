using MediatR;
using Interfaces;
using ViewModels;
using Commands.RankConfirmationInfo;

namespace Handler.RankConfirmationInfo
{
	public class SaveUpdateRankConfirmationInfoHandler : IRequestHandler<SaveUpdateRankConfirmationInfo, ResultViewModel>
	{
		private readonly IRankConfirmationInfo irankconfirmationinfo;
		public SaveUpdateRankConfirmationInfoHandler(IRankConfirmationInfo _irankconfirmationinfo)
		{
			irankconfirmationinfo = _irankconfirmationinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateRankConfirmationInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irankconfirmationinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
