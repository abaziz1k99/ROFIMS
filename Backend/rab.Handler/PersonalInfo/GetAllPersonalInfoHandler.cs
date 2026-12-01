using  rab.Models;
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
	public class GetAllPersonalInfoHandler : IRequestHandler<GetAllPersonalInfo, IQueryable<rab.Models.PersonalInfo>>
	{
		private readonly IPersonalInfo ipersonalinfo;
		public GetAllPersonalInfoHandler(IPersonalInfo _ipersonalinfo)
		{
			ipersonalinfo = _ipersonalinfo;
		}
		public async Task<IQueryable<rab.Models.PersonalInfo>> Handle(GetAllPersonalInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipersonalinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
