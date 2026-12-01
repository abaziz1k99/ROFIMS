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
	public class DeleteRABUnitCampHandler : IRequestHandler<DeleteRABUnitCamp, ResultViewModel>
	{
		private readonly IRABUnitCamp irabunitcamp;
		public DeleteRABUnitCampHandler(IRABUnitCamp _irabunitcamp)
		{
			irabunitcamp = _irabunitcamp;
		}
		public async Task<ResultViewModel> Handle(DeleteRABUnitCamp request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitcamp.DeleteAsync(x=> x.CampId == request.CampId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
