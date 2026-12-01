using  rab.Models;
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
	public class GetAllMOServHistoryHandler : IRequestHandler<GetAllMOServHistory, IQueryable<rab.Models.MOServHistory>>
	{
		private readonly IMOServHistory imoservhistory;
		public GetAllMOServHistoryHandler(IMOServHistory _imoservhistory)
		{
			imoservhistory = _imoservhistory;
		}
		public async Task<IQueryable<rab.Models.MOServHistory>> Handle(GetAllMOServHistory request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imoservhistory.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
