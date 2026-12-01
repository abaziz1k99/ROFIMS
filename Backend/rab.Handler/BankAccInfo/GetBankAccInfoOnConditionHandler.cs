using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.BankAccInfo;

namespace Handler.BankAccInfo
{
	public class GetBankAccInfoOnConditionHandler : IRequestHandler<GetBankAccInfoOnCondition, IQueryable<rab.Models.BankAccInfo>>
	{
		private readonly IBankAccInfo ibankaccinfo;
		public GetBankAccInfoOnConditionHandler(IBankAccInfo _ibankaccinfo)
		{
			ibankaccinfo = _ibankaccinfo;
		}
		public async Task<IQueryable<rab.Models.BankAccInfo>> Handle(GetBankAccInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ibankaccinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
