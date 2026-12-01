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
	public class DeleteBankAccInfoHandler : IRequestHandler<DeleteBankAccInfo, ResultViewModel>
	{
		private readonly IBankAccInfo ibankaccinfo;
		public DeleteBankAccInfoHandler(IBankAccInfo _ibankaccinfo)
		{
			ibankaccinfo = _ibankaccinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteBankAccInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ibankaccinfo.DeleteAsync(x=> x.EmployeeId == request.EmployeeId & x.BankInfoId == request.BankInfoId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
