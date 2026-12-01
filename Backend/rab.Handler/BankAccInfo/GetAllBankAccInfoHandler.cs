using  rab.Models;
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
	public class GetAllBankAccInfoHandler : IRequestHandler<GetAllBankAccInfo, IQueryable<rab.Models.BankAccInfo>>
	{
		private readonly IBankAccInfo ibankaccinfo;
		public GetAllBankAccInfoHandler(IBankAccInfo _ibankaccinfo)
		{
			ibankaccinfo = _ibankaccinfo;
		}
		public async Task<IQueryable<rab.Models.BankAccInfo>> Handle(GetAllBankAccInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ibankaccinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
