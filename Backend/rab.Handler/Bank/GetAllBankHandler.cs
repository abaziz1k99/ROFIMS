using  rab.Models;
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
	public class GetAllBankHandler : IRequestHandler<GetAllBank, IQueryable<rab.Models.Bank>>
	{
		private readonly IBank ibank;
		public GetAllBankHandler(IBank _ibank)
		{
			ibank = _ibank;
		}
		public async Task<IQueryable<rab.Models.Bank>> Handle(GetAllBank request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ibank.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
