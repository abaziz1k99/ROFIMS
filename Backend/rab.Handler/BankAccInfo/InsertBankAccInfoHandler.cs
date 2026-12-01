using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.BankAccInfo;

namespace Handler.BankAccInfo
{
	public class InsertBankAccInfoHandler : IRequestHandler<InsertBankAccInfo, ResultViewModel>
	{
		private readonly IBankAccInfo ibankaccinfo;
		public InsertBankAccInfoHandler(IBankAccInfo _ibankaccinfo)
		{
			ibankaccinfo = _ibankaccinfo;
		}
		public async Task<ResultViewModel> Handle(InsertBankAccInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ibankaccinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
