using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.ForeignVisitInfo;

namespace Handler.ForeignVisitInfo
{
	public class GetForeignVisitInfoOnConditionHandler : IRequestHandler<GetForeignVisitInfoOnCondition, IQueryable<rab.Models.ForeignVisitInfo>>
	{
		private readonly IForeignVisitInfo iforeignvisitinfo;
		public GetForeignVisitInfoOnConditionHandler(IForeignVisitInfo _iforeignvisitinfo)
		{
			iforeignvisitinfo = _iforeignvisitinfo;
		}
		public async Task<IQueryable<rab.Models.ForeignVisitInfo>> Handle(GetForeignVisitInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iforeignvisitinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
