using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RABUnitCamp;

namespace Handler.RABUnitCamp
{
	public class UpdateRABUnitCampHandler : IRequestHandler<UpdateRABUnitCamp, ResultViewModel>
	{
		private readonly IRABUnitCamp irabunitcamp;
		public UpdateRABUnitCampHandler(IRABUnitCamp _irabunitcamp)
		{
			irabunitcamp = _irabunitcamp;
		}
		public async Task<ResultViewModel> Handle(UpdateRABUnitCamp request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitcamp.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
