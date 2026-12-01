using MediatR;
using Interfaces;
using ViewModels;
using Commands.PromotionInfo;
using rab.Models;

namespace Handler.PromotionInfo
{
	public class SaveUpdatePromotionInfoHandler : IRequestHandler<SaveUpdatePromotionInfo, ResultViewModel>
	{
		private readonly IPromotionInfo ipromotioninfo;
		private readonly Entity db;
		public SaveUpdatePromotionInfoHandler(IPromotionInfo _ipromotioninfo, Entity _db)
		{
			ipromotioninfo = _ipromotioninfo;
			db = _db;
		}
		public async Task<ResultViewModel> Handle(SaveUpdatePromotionInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipromotioninfo.SaveUpdateAsync(request.expression,request.Model);
				await PromotionRankSync.SyncEmployeeRankIfLatestAsync(db, request.Model.EmployeeID, cancellationToken);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
