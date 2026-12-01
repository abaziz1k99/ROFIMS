using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.ForeignVisitFamilyInfo;

namespace Handler.ForeignVisitFamilyInfo
{
	public class GetForeignVisitFamilyInfoOnKeysHandler : IRequestHandler<GetForeignVisitFamilyInfoOnKeys, IQueryable<rab.Models.ForeignVisitFamilyInfo>>
	{
		private readonly IForeignVisitFamilyInfo iforeignvisitfamilyinfo;
		public GetForeignVisitFamilyInfoOnKeysHandler(IForeignVisitFamilyInfo _iforeignvisitfamilyinfo)
		{
			iforeignvisitfamilyinfo = _iforeignvisitfamilyinfo;
		}
		public async Task<IQueryable<rab.Models.ForeignVisitFamilyInfo>> Handle(GetForeignVisitFamilyInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iforeignvisitfamilyinfo.FindByConditionAsync(x=> x.EmployeeId == request.EmployeeId & x.ForeignVisitFamilyId == request.ForeignVisitFamilyId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
