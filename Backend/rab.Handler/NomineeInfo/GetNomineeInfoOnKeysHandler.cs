using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.NomineeInfo;

namespace Handler.NomineeInfo
{
	public class GetNomineeInfoOnKeysHandler : IRequestHandler<GetNomineeInfoOnKeys, IQueryable<rab.Models.NomineeInfo>>
	{
		private readonly INomineeInfo inomineeinfo;
		public GetNomineeInfoOnKeysHandler(INomineeInfo _inomineeinfo)
		{
			inomineeinfo = _inomineeinfo;
		}
		public async Task<IQueryable<rab.Models.NomineeInfo>> Handle(GetNomineeInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inomineeinfo.FindByConditionAsync(x=> x.EmployeeID == request.EmployeeID & x.FMID == request.FMID);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
