using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.Bank;

namespace Handler.Bank
{
	public class UpdateBankHandler : IRequestHandler<UpdateBank, ResultViewModel>
	{
		private readonly IBank ibank;
		public UpdateBankHandler(IBank _ibank)
		{
			ibank = _ibank;
		}
		public async Task<ResultViewModel> Handle(UpdateBank request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ibank.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
