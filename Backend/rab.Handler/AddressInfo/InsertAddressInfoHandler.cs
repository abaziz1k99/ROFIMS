using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.AddressInfo;

namespace Handler.AddressInfo
{
	public class InsertAddressInfoHandler : IRequestHandler<InsertAddressInfo, ResultViewModel>
	{
		private readonly IAddressInfo iaddressinfo;
		public InsertAddressInfoHandler(IAddressInfo _iaddressinfo)
		{
			iaddressinfo = _iaddressinfo;
		}
		public async Task<ResultViewModel> Handle(InsertAddressInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iaddressinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
