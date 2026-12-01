using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.RABUnitAOR;

namespace Handler.RABUnitAOR
{
	public class GetRABUnitAOROnConditionHandler : IRequestHandler<GetRABUnitAOROnCondition, IQueryable<rab.Models.RABUnitAOR>>
	{
		private readonly IRABUnitAOR irabunitaor;
		public GetRABUnitAOROnConditionHandler(IRABUnitAOR _irabunitaor)
		{
			irabunitaor = _irabunitaor;
		}
		public async Task<IQueryable<rab.Models.RABUnitAOR>> Handle(GetRABUnitAOROnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitaor.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
