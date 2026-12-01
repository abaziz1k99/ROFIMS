using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using Interfaces;
using ViewModels;
using Commands.PromotionInfo;

namespace Handler.PromotionInfo
{
	public class InsertPromotionInfoHandler : IRequestHandler<InsertPromotionInfo, ResultViewModel>
	{
		private readonly IPromotionInfo ipromotioninfo;
		private readonly Entity db;
		public InsertPromotionInfoHandler(IPromotionInfo _ipromotioninfo, Entity _db)
		{
			ipromotioninfo = _ipromotioninfo;
			db = _db;
		}
		public async Task<ResultViewModel> Handle(InsertPromotionInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipromotioninfo.SaveAsync(request.Model);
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
