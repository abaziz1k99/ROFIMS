using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.PermPostingMotherOrg;

namespace Handler.PermPostingMotherOrg
{
	public class GetPermPostingMotherOrgOnKeysHandler : IRequestHandler<GetPermPostingMotherOrgOnKeys, IQueryable<rab.Models.PermPostingMotherOrg>>
	{
		private readonly IPermPostingMotherOrg ipermpostingmotherorg;
		public GetPermPostingMotherOrgOnKeysHandler(IPermPostingMotherOrg _ipermpostingmotherorg)
		{
			ipermpostingmotherorg = _ipermpostingmotherorg;
		}
		public async Task<IQueryable<rab.Models.PermPostingMotherOrg>> Handle(GetPermPostingMotherOrgOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipermpostingmotherorg.FindByConditionAsync(x=> x.PermPostingId == request.PermPostingId & x.EmployeeId == request.EmployeeId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
