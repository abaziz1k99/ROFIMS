using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.PresentStatusInfo;

namespace Handler.PresentStatusInfo
{
	public class DeletePresentStatusInfoHandler : IRequestHandler<DeletePresentStatusInfo, ResultViewModel>
	{
		private readonly IPresentStatusInfo ipresentstatusinfo;
		public DeletePresentStatusInfoHandler(IPresentStatusInfo _ipresentstatusinfo)
		{
			ipresentstatusinfo = _ipresentstatusinfo;
		}
		public async Task<ResultViewModel> Handle(DeletePresentStatusInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipresentstatusinfo.DeleteAsync(x=> x.PresentStatusID == request.PresentStatusID & x.EmployeeID == request.EmployeeID);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
