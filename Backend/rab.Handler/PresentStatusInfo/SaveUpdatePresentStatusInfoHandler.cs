using MediatR;
using Interfaces;
using ViewModels;
using Commands.PresentStatusInfo;

namespace Handler.PresentStatusInfo
{
	public class SaveUpdatePresentStatusInfoHandler : IRequestHandler<SaveUpdatePresentStatusInfo, ResultViewModel>
	{
		private readonly IPresentStatusInfo ipresentstatusinfo;
		public SaveUpdatePresentStatusInfoHandler(IPresentStatusInfo _ipresentstatusinfo)
		{
			ipresentstatusinfo = _ipresentstatusinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdatePresentStatusInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipresentstatusinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
