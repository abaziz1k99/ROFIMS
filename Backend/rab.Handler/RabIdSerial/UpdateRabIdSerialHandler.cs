using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RabIdSerial;

namespace Handler.RabIdSerial
{
	public class UpdateRabIdSerialHandler : IRequestHandler<UpdateRabIdSerial, ResultViewModel>
	{
		private readonly IRabIdSerial irabidserial;
		public UpdateRabIdSerialHandler(IRabIdSerial _irabidserial)
		{
			irabidserial = _irabidserial;
		}
		public async Task<ResultViewModel> Handle(UpdateRabIdSerial request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabidserial.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
