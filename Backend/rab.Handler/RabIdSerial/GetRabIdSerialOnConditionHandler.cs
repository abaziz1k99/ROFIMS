using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.RabIdSerial;

namespace Handler.RabIdSerial
{
	public class GetRabIdSerialOnConditionHandler : IRequestHandler<GetRabIdSerialOnCondition, IQueryable<rab.Models.RabIdSerial>>
	{
		private readonly IRabIdSerial irabidserial;
		public GetRabIdSerialOnConditionHandler(IRabIdSerial _irabidserial)
		{
			irabidserial = _irabidserial;
		}
		public async Task<IQueryable<rab.Models.RabIdSerial>> Handle(GetRabIdSerialOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabidserial.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
