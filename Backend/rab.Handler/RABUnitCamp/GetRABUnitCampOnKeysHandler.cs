using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.RABUnitCamp;

namespace Handler.RABUnitCamp
{
	public class GetRABUnitCampOnKeysHandler : IRequestHandler<GetRABUnitCampOnKeys, IQueryable<rab.Models.RABUnitCamp>>
	{
		private readonly IRABUnitCamp irabunitcamp;
		public GetRABUnitCampOnKeysHandler(IRABUnitCamp _irabunitcamp)
		{
			irabunitcamp = _irabunitcamp;
		}
		public async Task<IQueryable<rab.Models.RABUnitCamp>> Handle(GetRABUnitCampOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitcamp.FindByConditionAsync(x=> x.CampId == request.CampId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
