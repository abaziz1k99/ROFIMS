using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.MotherOrg;

namespace Handler.MotherOrg
{
	public class GetMotherOrgOnKeysHandler : IRequestHandler<GetMotherOrgOnKeys, IQueryable<rab.Models.MotherOrg>>
	{
		private readonly IMotherOrg imotherorg;
		public GetMotherOrgOnKeysHandler(IMotherOrg _imotherorg)
		{
			imotherorg = _imotherorg;
		}
		public async Task<IQueryable<rab.Models.MotherOrg>> Handle(GetMotherOrgOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imotherorg.FindByConditionAsync(x=> x.OrgId == request.OrgId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
