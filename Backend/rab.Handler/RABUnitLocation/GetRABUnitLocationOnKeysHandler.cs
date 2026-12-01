using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.RABUnitLocation;

namespace Handler.RABUnitLocation
{
	public class GetRABUnitLocationOnKeysHandler : IRequestHandler<GetRABUnitLocationOnKeys, IQueryable<rab.Models.RABUnitLocation>>
	{
		private readonly IRABUnitLocation irabunitlocation;
		public GetRABUnitLocationOnKeysHandler(IRABUnitLocation _irabunitlocation)
		{
			irabunitlocation = _irabunitlocation;
		}
		public async Task<IQueryable<rab.Models.RABUnitLocation>> Handle(GetRABUnitLocationOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitlocation.FindByConditionAsync(x=> x.UnitLocationId == request.UnitLocationId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
