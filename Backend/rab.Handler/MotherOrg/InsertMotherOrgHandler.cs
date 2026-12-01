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
	public class InsertMotherOrgHandler : IRequestHandler<InsertMotherOrg, ResultViewModel>
	{
		private readonly IMotherOrg imotherorg;
		public InsertMotherOrgHandler(IMotherOrg _imotherorg)
		{
			imotherorg = _imotherorg;
		}
		public async Task<ResultViewModel> Handle(InsertMotherOrg request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imotherorg.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
