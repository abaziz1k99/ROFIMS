using MediatR;
using Interfaces;
using ViewModels;
using Commands.RankEquivalent;

namespace Handler.RankEquivalent
{
	public class SaveUpdateRankEquivalentHandler : IRequestHandler<SaveUpdateRankEquivalent, ResultViewModel>
	{
		private readonly IRankEquivalent irankequivalent;
		public SaveUpdateRankEquivalentHandler(IRankEquivalent _irankequivalent)
		{
			irankequivalent = _irankequivalent;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateRankEquivalent request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irankequivalent.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
