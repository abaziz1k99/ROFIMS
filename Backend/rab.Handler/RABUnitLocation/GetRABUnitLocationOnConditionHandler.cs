using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.RABUnitLocation;

namespace Handler.RABUnitLocation
{
	public class GetRABUnitLocationOnConditionHandler : IRequestHandler<GetRABUnitLocationOnCondition, IQueryable<rab.Models.RABUnitLocation>>
	{
		private readonly IRABUnitLocation irabunitlocation;
		public GetRABUnitLocationOnConditionHandler(IRABUnitLocation _irabunitlocation)
		{
			irabunitlocation = _irabunitlocation;
		}
		public async Task<IQueryable<rab.Models.RABUnitLocation>> Handle(GetRABUnitLocationOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitlocation.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
