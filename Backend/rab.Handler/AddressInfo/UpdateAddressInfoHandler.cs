using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.AddressInfo;

namespace Handler.AddressInfo
{
	public class UpdateAddressInfoHandler : IRequestHandler<UpdateAddressInfo, ResultViewModel>
	{
		private readonly IAddressInfo iaddressinfo;
		public UpdateAddressInfoHandler(IAddressInfo _iaddressinfo)
		{
			iaddressinfo = _iaddressinfo;
		}
		public async Task<ResultViewModel> Handle(UpdateAddressInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iaddressinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
