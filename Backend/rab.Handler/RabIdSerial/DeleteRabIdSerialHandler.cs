using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RabIdSerial;

namespace Handler.RabIdSerial
{
	public class DeleteRabIdSerialHandler : IRequestHandler<DeleteRabIdSerial, ResultViewModel>
	{
		private readonly IRabIdSerial irabidserial;
		public DeleteRabIdSerialHandler(IRabIdSerial _irabidserial)
		{
			irabidserial = _irabidserial;
		}
		public async Task<ResultViewModel> Handle(DeleteRabIdSerial request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabidserial.DeleteAsync(x=> x.RabIdSerialId == request.RabIdSerialId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
