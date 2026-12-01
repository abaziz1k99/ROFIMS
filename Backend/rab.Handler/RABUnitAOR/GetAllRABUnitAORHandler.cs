using  rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.RABUnitAOR;

namespace Handler.RABUnitAOR
{
	public class GetAllRABUnitAORHandler : IRequestHandler<GetAllRABUnitAOR, IQueryable<rab.Models.RABUnitAOR>>
	{
		private readonly IRABUnitAOR irabunitaor;
		public GetAllRABUnitAORHandler(IRABUnitAOR _irabunitaor)
		{
			irabunitaor = _irabunitaor;
		}
		public async Task<IQueryable<rab.Models.RABUnitAOR>> Handle(GetAllRABUnitAOR request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitaor.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
