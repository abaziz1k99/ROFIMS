using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.Bank;

namespace Handler.Bank
{
	public class DeleteBankHandler : IRequestHandler<DeleteBank, ResultViewModel>
	{
		private readonly IBank ibank;
		public DeleteBankHandler(IBank _ibank)
		{
			ibank = _ibank;
		}
		public async Task<ResultViewModel> Handle(DeleteBank request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ibank.DeleteAsync(x=> x.BankId == request.BankId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
