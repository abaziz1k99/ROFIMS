using MediatR;
using Interfaces;
using ViewModels;
using Commands.Bank;

namespace Handler.Bank
{
	public class SaveUpdateBankHandler : IRequestHandler<SaveUpdateBank, ResultViewModel>
	{
		private readonly IBank ibank;
		public SaveUpdateBankHandler(IBank _ibank)
		{
			ibank = _ibank;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateBank request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ibank.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
