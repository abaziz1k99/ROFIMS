using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RankEquivalent;

namespace Handler.RankEquivalent
{
	public class InsertRankEquivalentHandler : IRequestHandler<InsertRankEquivalent, ResultViewModel>
	{
		private readonly IRankEquivalent irankequivalent;
		public InsertRankEquivalentHandler(IRankEquivalent _irankequivalent)
		{
			irankequivalent = _irankequivalent;
		}
		public async Task<ResultViewModel> Handle(InsertRankEquivalent request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irankequivalent.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
