using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.AdditionalRemarksInfo;

namespace Handler.AdditionalRemarksInfo
{
	public class GetAdditionalRemarksInfoOnKeysHandler : IRequestHandler<GetAdditionalRemarksInfoOnKeys, IQueryable<rab.Models.AdditionalRemarksInfo>>
	{
		private readonly IAdditionalRemarksInfo iadditionalremarksinfo;
		public GetAdditionalRemarksInfoOnKeysHandler(IAdditionalRemarksInfo _iadditionalremarksinfo)
		{
			iadditionalremarksinfo = _iadditionalremarksinfo;
		}
		public async Task<IQueryable<rab.Models.AdditionalRemarksInfo>> Handle(GetAdditionalRemarksInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iadditionalremarksinfo.FindByConditionAsync(x=> x.AdditionalRemarksId == request.AdditionalRemarksId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
