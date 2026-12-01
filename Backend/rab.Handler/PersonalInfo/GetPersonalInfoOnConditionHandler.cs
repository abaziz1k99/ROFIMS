using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.PersonalInfo;

namespace Handler.PersonalInfo
{
	public class GetPersonalInfoOnConditionHandler : IRequestHandler<GetPersonalInfoOnCondition, IQueryable<rab.Models.PersonalInfo>>
	{
		private readonly IPersonalInfo ipersonalinfo;
		public GetPersonalInfoOnConditionHandler(IPersonalInfo _ipersonalinfo)
		{
			ipersonalinfo = _ipersonalinfo;
		}
		public async Task<IQueryable<rab.Models.PersonalInfo>> Handle(GetPersonalInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipersonalinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
