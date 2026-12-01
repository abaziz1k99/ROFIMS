using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RankEquivalent;

namespace Handler.RankEquivalent
{
	public class UpdateRankEquivalentHandler : IRequestHandler<UpdateRankEquivalent, ResultViewModel>
	{
		private readonly IRankEquivalent irankequivalent;
		public UpdateRankEquivalentHandler(IRankEquivalent _irankequivalent)
		{
			irankequivalent = _irankequivalent;
		}
		public async Task<ResultViewModel> Handle(UpdateRankEquivalent request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irankequivalent.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
