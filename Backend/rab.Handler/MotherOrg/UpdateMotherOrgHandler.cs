using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.MotherOrg;

namespace Handler.MotherOrg
{
	public class UpdateMotherOrgHandler : IRequestHandler<UpdateMotherOrg, ResultViewModel>
	{
		private readonly IMotherOrg imotherorg;
		public UpdateMotherOrgHandler(IMotherOrg _imotherorg)
		{
			imotherorg = _imotherorg;
		}
		public async Task<ResultViewModel> Handle(UpdateMotherOrg request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imotherorg.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
