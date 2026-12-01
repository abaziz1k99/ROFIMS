using  rab.Models;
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
	public class GetAllAddressInfoHandler : IRequestHandler<GetAllAddressInfo, IQueryable<rab.Models.AddressInfo>>
	{
		private readonly IAddressInfo iaddressinfo;
		public GetAllAddressInfoHandler(IAddressInfo _iaddressinfo)
		{
			iaddressinfo = _iaddressinfo;
		}
		public async Task<IQueryable<rab.Models.AddressInfo>> Handle(GetAllAddressInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iaddressinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
