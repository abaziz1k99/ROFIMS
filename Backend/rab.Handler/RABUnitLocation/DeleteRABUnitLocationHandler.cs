using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RABUnitLocation;

namespace Handler.RABUnitLocation
{
	public class DeleteRABUnitLocationHandler : IRequestHandler<DeleteRABUnitLocation, ResultViewModel>
	{
		private readonly IRABUnitLocation irabunitlocation;
		public DeleteRABUnitLocationHandler(IRABUnitLocation _irabunitlocation)
		{
			irabunitlocation = _irabunitlocation;
		}
		public async Task<ResultViewModel> Handle(DeleteRABUnitLocation request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitlocation.DeleteAsync(x=> x.UnitLocationId == request.UnitLocationId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
