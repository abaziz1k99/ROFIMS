using  rab.Models;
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
	public class GetAllRABUnitCampHandler : IRequestHandler<GetAllRABUnitCamp, IQueryable<rab.Models.RABUnitCamp>>
	{
		private readonly IRABUnitCamp irabunitcamp;
		public GetAllRABUnitCampHandler(IRABUnitCamp _irabunitcamp)
		{
			irabunitcamp = _irabunitcamp;
		}
		public async Task<IQueryable<rab.Models.RABUnitCamp>> Handle(GetAllRABUnitCamp request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitcamp.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
