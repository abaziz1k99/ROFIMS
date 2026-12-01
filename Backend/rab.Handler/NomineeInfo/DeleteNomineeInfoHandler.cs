using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.NomineeInfo;

namespace Handler.NomineeInfo
{
	public class DeleteNomineeInfoHandler : IRequestHandler<DeleteNomineeInfo, ResultViewModel>
	{
		private readonly INomineeInfo inomineeinfo;
		public DeleteNomineeInfoHandler(INomineeInfo _inomineeinfo)
		{
			inomineeinfo = _inomineeinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteNomineeInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inomineeinfo.DeleteAsync(x=> x.EmployeeID == request.EmployeeID & x.FMID == request.FMID);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
