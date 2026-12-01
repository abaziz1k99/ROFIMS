using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.BankAccInfo;

namespace Handler.BankAccInfo
{
	public class UpdateBankAccInfoHandler : IRequestHandler<UpdateBankAccInfo, ResultViewModel>
	{
		private readonly IBankAccInfo ibankaccinfo;
		public UpdateBankAccInfoHandler(IBankAccInfo _ibankaccinfo)
		{
			ibankaccinfo = _ibankaccinfo;
		}
		public async Task<ResultViewModel> Handle(UpdateBankAccInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ibankaccinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
