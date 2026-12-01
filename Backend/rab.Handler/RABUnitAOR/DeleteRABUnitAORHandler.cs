using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RABUnitAOR;

namespace Handler.RABUnitAOR
{
	public class DeleteRABUnitAORHandler : IRequestHandler<DeleteRABUnitAOR, ResultViewModel>
	{
		private readonly IRABUnitAOR irabunitaor;
		public DeleteRABUnitAORHandler(IRABUnitAOR _irabunitaor)
		{
			irabunitaor = _irabunitaor;
		}
		public async Task<ResultViewModel> Handle(DeleteRABUnitAOR request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitaor.DeleteAsync(x=> x.AORId == request.AORId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
