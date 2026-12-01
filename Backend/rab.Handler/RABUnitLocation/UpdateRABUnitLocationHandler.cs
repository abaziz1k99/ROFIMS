using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RABUnitLocation;

namespace Handler.RABUnitLocation
{
	public class UpdateRABUnitLocationHandler : IRequestHandler<UpdateRABUnitLocation, ResultViewModel>
	{
		private readonly IRABUnitLocation irabunitlocation;
		public UpdateRABUnitLocationHandler(IRABUnitLocation _irabunitlocation)
		{
			irabunitlocation = _irabunitlocation;
		}
		public async Task<ResultViewModel> Handle(UpdateRABUnitLocation request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitlocation.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
