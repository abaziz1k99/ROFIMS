using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.PromotionInfo;

namespace Handler.PromotionInfo
{
	public class DeletePromotionInfoHandler : IRequestHandler<DeletePromotionInfo, ResultViewModel>
	{
		private readonly IPromotionInfo ipromotioninfo;
		public DeletePromotionInfoHandler(IPromotionInfo _ipromotioninfo)
		{
			ipromotioninfo = _ipromotioninfo;
		}
		public async Task<ResultViewModel> Handle(DeletePromotionInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipromotioninfo.DeleteAsync(x=> x.EmployeeID == request.EmployeeID & x.PromotionID == request.PromotionID);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
