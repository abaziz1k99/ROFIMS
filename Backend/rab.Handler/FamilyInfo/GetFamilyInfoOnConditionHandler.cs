using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.FamilyInfo;

namespace Handler.FamilyInfo
{
	public class GetFamilyInfoOnConditionHandler : IRequestHandler<GetFamilyInfoOnCondition, IQueryable<rab.Models.FamilyInfo>>
	{
		private readonly IFamilyInfo ifamilyinfo;
		public GetFamilyInfoOnConditionHandler(IFamilyInfo _ifamilyinfo)
		{
			ifamilyinfo = _ifamilyinfo;
		}
		public async Task<IQueryable<rab.Models.FamilyInfo>> Handle(GetFamilyInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ifamilyinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
