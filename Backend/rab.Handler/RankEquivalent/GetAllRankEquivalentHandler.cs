using  rab.Models;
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
	public class GetAllRankEquivalentHandler : IRequestHandler<GetAllRankEquivalent, IQueryable<rab.Models.RankEquivalent>>
	{
		private readonly IRankEquivalent irankequivalent;
		public GetAllRankEquivalentHandler(IRankEquivalent _irankequivalent)
		{
			irankequivalent = _irankequivalent;
		}
		public async Task<IQueryable<rab.Models.RankEquivalent>> Handle(GetAllRankEquivalent request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irankequivalent.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
