using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.PromotionInfo;

namespace Handler.PromotionInfo
{
	public class UpdatePromotionInfoHandler : IRequestHandler<UpdatePromotionInfo, ResultViewModel>
	{
		private readonly IPromotionInfo ipromotioninfo;
		public UpdatePromotionInfoHandler(IPromotionInfo _ipromotioninfo)
		{
			ipromotioninfo = _ipromotioninfo;
		}
		public async Task<ResultViewModel> Handle(UpdatePromotionInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipromotioninfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
