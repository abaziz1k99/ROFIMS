using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RABUnitCamp;

namespace Handler.RABUnitCamp
{
	public class InsertRABUnitCampHandler : IRequestHandler<InsertRABUnitCamp, ResultViewModel>
	{
		private readonly IRABUnitCamp irabunitcamp;
		public InsertRABUnitCampHandler(IRABUnitCamp _irabunitcamp)
		{
			irabunitcamp = _irabunitcamp;
		}
		public async Task<ResultViewModel> Handle(InsertRABUnitCamp request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitcamp.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
