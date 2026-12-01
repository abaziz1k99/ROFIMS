using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.PermPostingMotherOrg;

namespace Handler.PermPostingMotherOrg
{
	public class UpdatePermPostingMotherOrgHandler : IRequestHandler<UpdatePermPostingMotherOrg, ResultViewModel>
	{
		private readonly IPermPostingMotherOrg ipermpostingmotherorg;
		public UpdatePermPostingMotherOrgHandler(IPermPostingMotherOrg _ipermpostingmotherorg)
		{
			ipermpostingmotherorg = _ipermpostingmotherorg;
		}
		public async Task<ResultViewModel> Handle(UpdatePermPostingMotherOrg request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipermpostingmotherorg.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
