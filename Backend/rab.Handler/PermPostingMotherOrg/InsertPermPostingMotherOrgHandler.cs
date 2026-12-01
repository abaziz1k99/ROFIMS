using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.PermPostingMotherOrg;

namespace Handler.PermPostingMotherOrg
{
	public class InsertPermPostingMotherOrgHandler : IRequestHandler<InsertPermPostingMotherOrg, ResultViewModel>
	{
		private readonly IPermPostingMotherOrg ipermpostingmotherorg;
		public InsertPermPostingMotherOrgHandler(IPermPostingMotherOrg _ipermpostingmotherorg)
		{
			ipermpostingmotherorg = _ipermpostingmotherorg;
		}
		public async Task<ResultViewModel> Handle(InsertPermPostingMotherOrg request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipermpostingmotherorg.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
