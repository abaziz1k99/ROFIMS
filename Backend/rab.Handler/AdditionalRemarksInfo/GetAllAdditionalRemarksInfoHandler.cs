using  rab.Models;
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
	public class GetAllAdditionalRemarksInfoHandler : IRequestHandler<GetAllAdditionalRemarksInfo, IQueryable<rab.Models.AdditionalRemarksInfo>>
	{
		private readonly IAdditionalRemarksInfo iadditionalremarksinfo;
		public GetAllAdditionalRemarksInfoHandler(IAdditionalRemarksInfo _iadditionalremarksinfo)
		{
			iadditionalremarksinfo = _iadditionalremarksinfo;
		}
		public async Task<IQueryable<rab.Models.AdditionalRemarksInfo>> Handle(GetAllAdditionalRemarksInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iadditionalremarksinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
