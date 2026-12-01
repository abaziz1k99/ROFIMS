using  rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.ForeignVisitInfo;

namespace Handler.ForeignVisitInfo
{
	public class GetAllForeignVisitInfoHandler : IRequestHandler<GetAllForeignVisitInfo, IQueryable<rab.Models.ForeignVisitInfo>>
	{
		private readonly IForeignVisitInfo iforeignvisitinfo;
		public GetAllForeignVisitInfoHandler(IForeignVisitInfo _iforeignvisitinfo)
		{
			iforeignvisitinfo = _iforeignvisitinfo;
		}
		public async Task<IQueryable<rab.Models.ForeignVisitInfo>> Handle(GetAllForeignVisitInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iforeignvisitinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
