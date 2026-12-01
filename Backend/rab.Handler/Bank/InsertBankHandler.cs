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
	public class InsertBankHandler : IRequestHandler<InsertBank, ResultViewModel>
	{
		private readonly IBank ibank;
		public InsertBankHandler(IBank _ibank)
		{
			ibank = _ibank;
		}
		public async Task<ResultViewModel> Handle(InsertBank request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ibank.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
