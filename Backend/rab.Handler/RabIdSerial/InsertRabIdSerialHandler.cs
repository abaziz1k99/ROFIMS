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
	public class InsertRabIdSerialHandler : IRequestHandler<InsertRabIdSerial, ResultViewModel>
	{
		private readonly IRabIdSerial irabidserial;
		public InsertRabIdSerialHandler(IRabIdSerial _irabidserial)
		{
			irabidserial = _irabidserial;
		}
		public async Task<ResultViewModel> Handle(InsertRabIdSerial request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabidserial.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
