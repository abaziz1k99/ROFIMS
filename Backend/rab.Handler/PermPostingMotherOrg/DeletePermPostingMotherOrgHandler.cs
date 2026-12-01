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
	public class DeletePermPostingMotherOrgHandler : IRequestHandler<DeletePermPostingMotherOrg, ResultViewModel>
	{
		private readonly IPermPostingMotherOrg ipermpostingmotherorg;
		public DeletePermPostingMotherOrgHandler(IPermPostingMotherOrg _ipermpostingmotherorg)
		{
			ipermpostingmotherorg = _ipermpostingmotherorg;
		}
		public async Task<ResultViewModel> Handle(DeletePermPostingMotherOrg request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipermpostingmotherorg.DeleteAsync(x=> x.PermPostingId == request.PermPostingId & x.EmployeeId == request.EmployeeId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
