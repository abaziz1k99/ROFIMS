using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.LeaveInfo;

namespace Handler.LeaveInfo
{
	public class InsertLeaveInfoHandler : IRequestHandler<InsertLeaveInfo, ResultViewModel>
	{
		private readonly ILeaveInfo ileaveinfo;
		public InsertLeaveInfoHandler(ILeaveInfo _ileaveinfo)
		{
			ileaveinfo = _ileaveinfo;
		}
		public async Task<ResultViewModel> Handle(InsertLeaveInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ileaveinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
