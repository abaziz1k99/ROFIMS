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
	public class InsertForeignVisitInfoHandler : IRequestHandler<InsertForeignVisitInfo, ResultViewModel>
	{
		private readonly IForeignVisitInfo iforeignvisitinfo;
		public InsertForeignVisitInfoHandler(IForeignVisitInfo _iforeignvisitinfo)
		{
			iforeignvisitinfo = _iforeignvisitinfo;
		}
		public async Task<ResultViewModel> Handle(InsertForeignVisitInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iforeignvisitinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
