using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.PersonalInfo;

namespace Handler.PersonalInfo
{
	public class GetPersonalInfoOnKeysHandler : IRequestHandler<GetPersonalInfoOnKeys, IQueryable<rab.Models.PersonalInfo>>
	{
		private readonly IPersonalInfo ipersonalinfo;
		public GetPersonalInfoOnKeysHandler(IPersonalInfo _ipersonalinfo)
		{
			ipersonalinfo = _ipersonalinfo;
		}
		public async Task<IQueryable<rab.Models.PersonalInfo>> Handle(GetPersonalInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipersonalinfo.FindByConditionAsync(x=> x.EmployeeID == request.EmployeeID);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
