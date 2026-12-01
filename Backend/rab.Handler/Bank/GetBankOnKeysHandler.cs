using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.Bank;

namespace Handler.Bank
{
	public class GetBankOnKeysHandler : IRequestHandler<GetBankOnKeys, IQueryable<rab.Models.Bank>>
	{
		private readonly IBank ibank;
		public GetBankOnKeysHandler(IBank _ibank)
		{
			ibank = _ibank;
		}
		public async Task<IQueryable<rab.Models.Bank>> Handle(GetBankOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ibank.FindByConditionAsync(x=> x.BankId == request.BankId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
