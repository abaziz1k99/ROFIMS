using MediatR;
using Interfaces;
using ViewModels;
using Commands.AddressInfo;

namespace Handler.AddressInfo
{
	public class SaveUpdateAddressInfoHandler : IRequestHandler<SaveUpdateAddressInfo, ResultViewModel>
	{
		private readonly IAddressInfo iaddressinfo;
		public SaveUpdateAddressInfoHandler(IAddressInfo _iaddressinfo)
		{
			iaddressinfo = _iaddressinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateAddressInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iaddressinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
