using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.ForeignVisitInfo;

namespace Handler.ForeignVisitInfo
{
	public class DeleteForeignVisitInfoHandler : IRequestHandler<DeleteForeignVisitInfo, ResultViewModel>
	{
		private readonly IForeignVisitInfo iforeignvisitinfo;
		public DeleteForeignVisitInfoHandler(IForeignVisitInfo _iforeignvisitinfo)
		{
			iforeignvisitinfo = _iforeignvisitinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteForeignVisitInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iforeignvisitinfo.DeleteAsync(x=> x.EmployeeId == request.EmployeeId & x.ForeignVisitId == request.ForeignVisitId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
