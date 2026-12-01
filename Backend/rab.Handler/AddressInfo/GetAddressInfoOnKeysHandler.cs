using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.AddressInfo;

namespace Handler.AddressInfo
{
	public class GetAddressInfoOnKeysHandler : IRequestHandler<GetAddressInfoOnKeys, IQueryable<rab.Models.AddressInfo>>
	{
		private readonly IAddressInfo iaddressinfo;
		public GetAddressInfoOnKeysHandler(IAddressInfo _iaddressinfo)
		{
			iaddressinfo = _iaddressinfo;
		}
		public async Task<IQueryable<rab.Models.AddressInfo>> Handle(GetAddressInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iaddressinfo.FindByConditionAsync(x=> x.EmployeeID == request.EmployeeID & x.AddressId == request.AddressId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
