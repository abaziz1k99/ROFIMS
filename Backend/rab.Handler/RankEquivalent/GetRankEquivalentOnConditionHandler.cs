using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.RankEquivalent;

namespace Handler.RankEquivalent
{
	public class GetRankEquivalentOnConditionHandler : IRequestHandler<GetRankEquivalentOnCondition, IQueryable<rab.Models.RankEquivalent>>
	{
		private readonly IRankEquivalent irankequivalent;
		public GetRankEquivalentOnConditionHandler(IRankEquivalent _irankequivalent)
		{
			irankequivalent = _irankequivalent;
		}
		public async Task<IQueryable<rab.Models.RankEquivalent>> Handle(GetRankEquivalentOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irankequivalent.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
