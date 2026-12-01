using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.RABUnitCamp;

namespace Handler.RABUnitCamp
{
	public class GetRABUnitCampOnConditionHandler : IRequestHandler<GetRABUnitCampOnCondition, IQueryable<rab.Models.RABUnitCamp>>
	{
		private readonly IRABUnitCamp irabunitcamp;
		public GetRABUnitCampOnConditionHandler(IRABUnitCamp _irabunitcamp)
		{
			irabunitcamp = _irabunitcamp;
		}
		public async Task<IQueryable<rab.Models.RABUnitCamp>> Handle(GetRABUnitCampOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitcamp.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
