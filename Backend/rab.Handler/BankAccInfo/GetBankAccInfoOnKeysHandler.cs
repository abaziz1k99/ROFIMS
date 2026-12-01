using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.BankAccInfo;

namespace Handler.BankAccInfo
{
	public class GetBankAccInfoOnKeysHandler : IRequestHandler<GetBankAccInfoOnKeys, IQueryable<rab.Models.BankAccInfo>>
	{
		private readonly IBankAccInfo ibankaccinfo;
		public GetBankAccInfoOnKeysHandler(IBankAccInfo _ibankaccinfo)
		{
			ibankaccinfo = _ibankaccinfo;
		}
		public async Task<IQueryable<rab.Models.BankAccInfo>> Handle(GetBankAccInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ibankaccinfo.FindByConditionAsync(x=> x.EmployeeId == request.EmployeeId & x.BankInfoId == request.BankInfoId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
