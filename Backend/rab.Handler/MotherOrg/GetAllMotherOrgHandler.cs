using  rab.Models;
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
	public class GetAllMotherOrgHandler : IRequestHandler<GetAllMotherOrg, IQueryable<rab.Models.MotherOrg>>
	{
		private readonly IMotherOrg imotherorg;
		public GetAllMotherOrgHandler(IMotherOrg _imotherorg)
		{
			imotherorg = _imotherorg;
		}
		public async Task<IQueryable<rab.Models.MotherOrg>> Handle(GetAllMotherOrg request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imotherorg.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
