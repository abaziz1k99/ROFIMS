using rab.Models;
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
	public class GetForeignVisitInfoOnKeysHandler : IRequestHandler<GetForeignVisitInfoOnKeys, IQueryable<rab.Models.ForeignVisitInfo>>
	{
		private readonly IForeignVisitInfo iforeignvisitinfo;
		public GetForeignVisitInfoOnKeysHandler(IForeignVisitInfo _iforeignvisitinfo)
		{
			iforeignvisitinfo = _iforeignvisitinfo;
		}
		public async Task<IQueryable<rab.Models.ForeignVisitInfo>> Handle(GetForeignVisitInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iforeignvisitinfo.FindByConditionAsync(x=> x.EmployeeId == request.EmployeeId & x.ForeignVisitId == request.ForeignVisitId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
