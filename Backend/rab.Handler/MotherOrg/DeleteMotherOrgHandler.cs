using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.MotherOrg;

namespace Handler.MotherOrg
{
	public class DeleteMotherOrgHandler : IRequestHandler<DeleteMotherOrg, ResultViewModel>
	{
		private readonly IMotherOrg imotherorg;
		public DeleteMotherOrgHandler(IMotherOrg _imotherorg)
		{
			imotherorg = _imotherorg;
		}
		public async Task<ResultViewModel> Handle(DeleteMotherOrg request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imotherorg.DeleteAsync(x=> x.OrgId == request.OrgId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
