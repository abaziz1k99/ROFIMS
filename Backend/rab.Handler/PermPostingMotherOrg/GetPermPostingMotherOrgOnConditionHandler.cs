using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.PermPostingMotherOrg;

namespace Handler.PermPostingMotherOrg
{
	public class GetPermPostingMotherOrgOnConditionHandler : IRequestHandler<GetPermPostingMotherOrgOnCondition, IQueryable<rab.Models.PermPostingMotherOrg>>
	{
		private readonly IPermPostingMotherOrg ipermpostingmotherorg;
		public GetPermPostingMotherOrgOnConditionHandler(IPermPostingMotherOrg _ipermpostingmotherorg)
		{
			ipermpostingmotherorg = _ipermpostingmotherorg;
		}
		public async Task<IQueryable<rab.Models.PermPostingMotherOrg>> Handle(GetPermPostingMotherOrgOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipermpostingmotherorg.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
