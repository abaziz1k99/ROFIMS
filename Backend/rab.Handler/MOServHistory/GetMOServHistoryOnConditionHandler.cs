using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.MOServHistory;

namespace Handler.MOServHistory
{
	public class GetMOServHistoryOnConditionHandler : IRequestHandler<GetMOServHistoryOnCondition, IQueryable<rab.Models.MOServHistory>>
	{
		private readonly IMOServHistory imoservhistory;
		public GetMOServHistoryOnConditionHandler(IMOServHistory _imoservhistory)
		{
			imoservhistory = _imoservhistory;
		}
		public async Task<IQueryable<rab.Models.MOServHistory>> Handle(GetMOServHistoryOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imoservhistory.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
