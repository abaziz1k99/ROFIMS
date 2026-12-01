using  rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.PresentStatusInfo;

namespace Handler.PresentStatusInfo
{
	public class GetAllPresentStatusInfoHandler : IRequestHandler<GetAllPresentStatusInfo, IQueryable<rab.Models.PresentStatusInfo>>
	{
		private readonly IPresentStatusInfo ipresentstatusinfo;
		public GetAllPresentStatusInfoHandler(IPresentStatusInfo _ipresentstatusinfo)
		{
			ipresentstatusinfo = _ipresentstatusinfo;
		}
		public async Task<IQueryable<rab.Models.PresentStatusInfo>> Handle(GetAllPresentStatusInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipresentstatusinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
