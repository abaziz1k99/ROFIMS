using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.MOServHistory;

namespace Handler.MOServHistory
{
	public class GetMOServHistoryOnKeysHandler : IRequestHandler<GetMOServHistoryOnKeys, IQueryable<rab.Models.MOServHistory>>
	{
		private readonly IMOServHistory imoservhistory;
		public GetMOServHistoryOnKeysHandler(IMOServHistory _imoservhistory)
		{
			imoservhistory = _imoservhistory;
		}
		public async Task<IQueryable<rab.Models.MOServHistory>> Handle(GetMOServHistoryOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imoservhistory.FindByConditionAsync(x=> x.ServHisID == request.ServHisID);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
