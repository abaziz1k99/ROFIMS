using  rab.Models;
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
	public class GetAllRABUnitLocationHandler : IRequestHandler<GetAllRABUnitLocation, IQueryable<rab.Models.RABUnitLocation>>
	{
		private readonly IRABUnitLocation irabunitlocation;
		public GetAllRABUnitLocationHandler(IRABUnitLocation _irabunitlocation)
		{
			irabunitlocation = _irabunitlocation;
		}
		public async Task<IQueryable<rab.Models.RABUnitLocation>> Handle(GetAllRABUnitLocation request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitlocation.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
