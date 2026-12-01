using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.MotherOrg;

namespace Handler.MotherOrg
{
	public class GetMotherOrgOnConditionHandler : IRequestHandler<GetMotherOrgOnCondition, IQueryable<rab.Models.MotherOrg>>
	{
		private readonly IMotherOrg imotherorg;
		public GetMotherOrgOnConditionHandler(IMotherOrg _imotherorg)
		{
			imotherorg = _imotherorg;
		}
		public async Task<IQueryable<rab.Models.MotherOrg>> Handle(GetMotherOrgOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imotherorg.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
