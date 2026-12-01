using rab.Models;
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
	public class GetRABUnitAOROnKeysHandler : IRequestHandler<GetRABUnitAOROnKeys, IQueryable<rab.Models.RABUnitAOR>>
	{
		private readonly IRABUnitAOR irabunitaor;
		public GetRABUnitAOROnKeysHandler(IRABUnitAOR _irabunitaor)
		{
			irabunitaor = _irabunitaor;
		}
		public async Task<IQueryable<rab.Models.RABUnitAOR>> Handle(GetRABUnitAOROnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitaor.FindByConditionAsync(x=> x.AORId == request.AORId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
