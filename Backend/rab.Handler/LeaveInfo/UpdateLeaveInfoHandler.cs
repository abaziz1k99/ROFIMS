using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.LeaveInfo;

namespace Handler.LeaveInfo
{
	public class UpdateLeaveInfoHandler : IRequestHandler<UpdateLeaveInfo, ResultViewModel>
	{
		private readonly ILeaveInfo ileaveinfo;
		public UpdateLeaveInfoHandler(ILeaveInfo _ileaveinfo)
		{
			ileaveinfo = _ileaveinfo;
		}
		public async Task<ResultViewModel> Handle(UpdateLeaveInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ileaveinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
