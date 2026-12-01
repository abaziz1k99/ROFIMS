using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.ForeignVisitInfo;

namespace Handler.ForeignVisitInfo
{
	public class UpdateForeignVisitInfoHandler : IRequestHandler<UpdateForeignVisitInfo, ResultViewModel>
	{
		private readonly IForeignVisitInfo iforeignvisitinfo;
		public UpdateForeignVisitInfoHandler(IForeignVisitInfo _iforeignvisitinfo)
		{
			iforeignvisitinfo = _iforeignvisitinfo;
		}
		public async Task<ResultViewModel> Handle(UpdateForeignVisitInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iforeignvisitinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
