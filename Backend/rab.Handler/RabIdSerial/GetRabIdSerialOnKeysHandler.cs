using rab.Models;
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
	public class GetRabIdSerialOnKeysHandler : IRequestHandler<GetRabIdSerialOnKeys, IQueryable<rab.Models.RabIdSerial>>
	{
		private readonly IRabIdSerial irabidserial;
		public GetRabIdSerialOnKeysHandler(IRabIdSerial _irabidserial)
		{
			irabidserial = _irabidserial;
		}
		public async Task<IQueryable<rab.Models.RabIdSerial>> Handle(GetRabIdSerialOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabidserial.FindByConditionAsync(x=> x.RabIdSerialId == request.RabIdSerialId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
