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
	public class DeleteRankEquivalentHandler : IRequestHandler<DeleteRankEquivalent, ResultViewModel>
	{
		private readonly IRankEquivalent irankequivalent;
		public DeleteRankEquivalentHandler(IRankEquivalent _irankequivalent)
		{
			irankequivalent = _irankequivalent;
		}
		public async Task<ResultViewModel> Handle(DeleteRankEquivalent request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irankequivalent.DeleteAsync(x=> x.EquivalentNameID == request.EquivalentNameID & x.MotherOrgRankId == request.MotherOrgRankId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
