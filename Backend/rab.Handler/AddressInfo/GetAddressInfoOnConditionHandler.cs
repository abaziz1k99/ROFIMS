using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.AddressInfo;

namespace Handler.AddressInfo
{
	public class GetAddressInfoOnConditionHandler : IRequestHandler<GetAddressInfoOnCondition, IQueryable<rab.Models.AddressInfo>>
	{
		private readonly IAddressInfo iaddressinfo;
		public GetAddressInfoOnConditionHandler(IAddressInfo _iaddressinfo)
		{
			iaddressinfo = _iaddressinfo;
		}
		public async Task<IQueryable<rab.Models.AddressInfo>> Handle(GetAddressInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iaddressinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
