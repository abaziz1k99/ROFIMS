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
	public class InsertRABUnitLocationHandler : IRequestHandler<InsertRABUnitLocation, ResultViewModel>
	{
		private readonly IRABUnitLocation irabunitlocation;
		public InsertRABUnitLocationHandler(IRABUnitLocation _irabunitlocation)
		{
			irabunitlocation = _irabunitlocation;
		}
		public async Task<ResultViewModel> Handle(InsertRABUnitLocation request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitlocation.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
