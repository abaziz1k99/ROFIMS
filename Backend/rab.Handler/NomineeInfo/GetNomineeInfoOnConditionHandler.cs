using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.NomineeInfo;

namespace Handler.NomineeInfo
{
	public class GetNomineeInfoOnConditionHandler : IRequestHandler<GetNomineeInfoOnCondition, IQueryable<rab.Models.NomineeInfo>>
	{
		private readonly INomineeInfo inomineeinfo;
		public GetNomineeInfoOnConditionHandler(INomineeInfo _inomineeinfo)
		{
			inomineeinfo = _inomineeinfo;
		}
		public async Task<IQueryable<rab.Models.NomineeInfo>> Handle(GetNomineeInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inomineeinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
