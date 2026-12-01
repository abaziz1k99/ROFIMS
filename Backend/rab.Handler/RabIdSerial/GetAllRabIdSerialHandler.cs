using  rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.RabIdSerial;

namespace Handler.RabIdSerial
{
	public class GetAllRabIdSerialHandler : IRequestHandler<GetAllRabIdSerial, IQueryable<rab.Models.RabIdSerial>>
	{
		private readonly IRabIdSerial irabidserial;
		public GetAllRabIdSerialHandler(IRabIdSerial _irabidserial)
		{
			irabidserial = _irabidserial;
		}
		public async Task<IQueryable<rab.Models.RabIdSerial>> Handle(GetAllRabIdSerial request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabidserial.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
