using MediatR;
using Interfaces;
using ViewModels;
using Commands.BankAccInfo;

namespace Handler.BankAccInfo
{
	public class SaveUpdateBankAccInfoHandler : IRequestHandler<SaveUpdateBankAccInfo, ResultViewModel>
	{
		private readonly IBankAccInfo ibankaccinfo;
		public SaveUpdateBankAccInfoHandler(IBankAccInfo _ibankaccinfo)
		{
			ibankaccinfo = _ibankaccinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateBankAccInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ibankaccinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
