using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.ForeignVisitFamilyInfo;

namespace Handler.ForeignVisitFamilyInfo
{
	public class GetForeignVisitFamilyInfoOnConditionHandler : IRequestHandler<GetForeignVisitFamilyInfoOnCondition, IQueryable<rab.Models.ForeignVisitFamilyInfo>>
	{
		private readonly IForeignVisitFamilyInfo iforeignvisitfamilyinfo;
		public GetForeignVisitFamilyInfoOnConditionHandler(IForeignVisitFamilyInfo _iforeignvisitfamilyinfo)
		{
			iforeignvisitfamilyinfo = _iforeignvisitfamilyinfo;
		}
		public async Task<IQueryable<rab.Models.ForeignVisitFamilyInfo>> Handle(GetForeignVisitFamilyInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iforeignvisitfamilyinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
