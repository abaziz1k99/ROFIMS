using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.AdditionalRemarksInfo;

namespace Handler.AdditionalRemarksInfo
{
	public class GetAdditionalRemarksInfoOnConditionHandler : IRequestHandler<GetAdditionalRemarksInfoOnCondition, IQueryable<rab.Models.AdditionalRemarksInfo>>
	{
		private readonly IAdditionalRemarksInfo iadditionalremarksinfo;
		public GetAdditionalRemarksInfoOnConditionHandler(IAdditionalRemarksInfo _iadditionalremarksinfo)
		{
			iadditionalremarksinfo = _iadditionalremarksinfo;
		}
		public async Task<IQueryable<rab.Models.AdditionalRemarksInfo>> Handle(GetAdditionalRemarksInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iadditionalremarksinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
