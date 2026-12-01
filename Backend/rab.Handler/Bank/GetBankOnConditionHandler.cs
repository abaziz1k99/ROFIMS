using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.Bank;

namespace Handler.Bank
{
	public class GetBankOnConditionHandler : IRequestHandler<GetBankOnCondition, IQueryable<rab.Models.Bank>>
	{
		private readonly IBank ibank;
		public GetBankOnConditionHandler(IBank _ibank)
		{
			ibank = _ibank;
		}
		public async Task<IQueryable<rab.Models.Bank>> Handle(GetBankOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ibank.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
