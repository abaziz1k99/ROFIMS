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
	public class GetConfidentialRemarksInfoByEmployeeIdHandler : IRequestHandler<GetConfidentialRemarksInfoByEmployeeId, IQueryable<rab.Models.AdditionalRemarksInfo>>
	{
		private readonly IAdditionalRemarksInfo iadditionalremarksinfo;
		public GetConfidentialRemarksInfoByEmployeeIdHandler(IAdditionalRemarksInfo _iadditionalremarksinfo)
		{
			iadditionalremarksinfo = _iadditionalremarksinfo;
		}
		public async Task<IQueryable<rab.Models.AdditionalRemarksInfo>> Handle(GetConfidentialRemarksInfoByEmployeeId request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iadditionalremarksinfo.FindByConditionAsync(x => x.EmployeeID == request.EmployeeID && x.IsConfidential);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
