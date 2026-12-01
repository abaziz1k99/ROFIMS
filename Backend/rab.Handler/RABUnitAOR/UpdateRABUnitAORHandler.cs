using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RABUnitAOR;

namespace Handler.RABUnitAOR
{
	public class UpdateRABUnitAORHandler : IRequestHandler<UpdateRABUnitAOR, ResultViewModel>
	{
		private readonly IRABUnitAOR irabunitaor;
		public UpdateRABUnitAORHandler(IRABUnitAOR _irabunitaor)
		{
			irabunitaor = _irabunitaor;
		}
		public async Task<ResultViewModel> Handle(UpdateRABUnitAOR request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitaor.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
