using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.RankEquivalent;

namespace Handler.RankEquivalent
{
	public class GetRankEquivalentOnKeysHandler : IRequestHandler<GetRankEquivalentOnKeys, IQueryable<rab.Models.RankEquivalent>>
	{
		private readonly IRankEquivalent irankequivalent;
		public GetRankEquivalentOnKeysHandler(IRankEquivalent _irankequivalent)
		{
			irankequivalent = _irankequivalent;
		}
		public async Task<IQueryable<rab.Models.RankEquivalent>> Handle(GetRankEquivalentOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irankequivalent.FindByConditionAsync(x=> x.EquivalentNameID == request.EquivalentNameID & x.MotherOrgRankId == request.MotherOrgRankId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
