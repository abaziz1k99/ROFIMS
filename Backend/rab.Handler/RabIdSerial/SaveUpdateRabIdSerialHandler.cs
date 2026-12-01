using MediatR;
using Interfaces;
using ViewModels;
using Commands.RabIdSerial;

namespace Handler.RabIdSerial
{
	public class SaveUpdateRabIdSerialHandler : IRequestHandler<SaveUpdateRabIdSerial, ResultViewModel>
	{
		private readonly IRabIdSerial irabidserial;
		public SaveUpdateRabIdSerialHandler(IRabIdSerial _irabidserial)
		{
			irabidserial = _irabidserial;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateRabIdSerial request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabidserial.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
