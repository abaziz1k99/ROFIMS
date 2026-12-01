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
	public class DeleteAddressInfoHandler : IRequestHandler<DeleteAddressInfo, ResultViewModel>
	{
		private readonly IAddressInfo iaddressinfo;
		public DeleteAddressInfoHandler(IAddressInfo _iaddressinfo)
		{
			iaddressinfo = _iaddressinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteAddressInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iaddressinfo.DeleteAsync(x=> x.EmployeeID == request.EmployeeID & x.AddressId == request.AddressId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
