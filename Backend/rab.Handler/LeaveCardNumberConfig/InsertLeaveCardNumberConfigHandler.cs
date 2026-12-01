using rab.Models;
using System;
using System.Linq;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.LeaveCardNumberConfig;

namespace Handler.LeaveCardNumberConfig
{
	public class InsertLeaveCardNumberConfigHandler : IRequestHandler<InsertLeaveCardNumberConfig, ResultViewModel>
	{
		private readonly ILeaveCardNumberConfig _repo;
		public InsertLeaveCardNumberConfigHandler(ILeaveCardNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(InsertLeaveCardNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				// Singleton: only one config row globally — admin updates it after the first save.
				var existing = await _repo.FindAllAsync();
				if (existing != null && existing.Any())
				{
					return new ResultViewModel
					{
						StatusCode = 400,
						Description = "A leave card number configuration already exists. Update the existing row instead of creating a new one."
					};
				}

				var model = request.Model;
				model.ConfigId = 0;
				model.CurrentId = null; // First approval will seed from MinId.
				model.CreatedDate = DateTimeOffset.UtcNow;
				model.Lastupdate = DateTimeOffset.UtcNow;
				return await _repo.SaveAsync(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
