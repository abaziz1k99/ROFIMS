using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.FamilyInfo;

namespace Handler.FamilyInfo
{
	public class GetFamilyInfoOnKeysHandler : IRequestHandler<GetFamilyInfoOnKeys, IQueryable<rab.Models.FamilyInfo>>
	{
		private readonly IFamilyInfo ifamilyinfo;
		public GetFamilyInfoOnKeysHandler(IFamilyInfo _ifamilyinfo)
		{
			ifamilyinfo = _ifamilyinfo;
		}
		public async Task<IQueryable<rab.Models.FamilyInfo>> Handle(GetFamilyInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ifamilyinfo.FindByConditionAsync(x=> x.EmployeeId == request.EmployeeId & x.FMID == request.FMID);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
