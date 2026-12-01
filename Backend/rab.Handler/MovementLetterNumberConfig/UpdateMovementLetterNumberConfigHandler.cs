using rab.Models;
using System;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.MovementLetterNumberConfig;

namespace Handler.MovementLetterNumberConfig
{
	public class UpdateMovementLetterNumberConfigHandler : IRequestHandler<UpdateMovementLetterNumberConfig, ResultViewModel>
	{
		private readonly IMovementLetterNumberConfig _repo;
		public UpdateMovementLetterNumberConfigHandler(IMovementLetterNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(UpdateMovementLetterNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				var model = request.Model;

				// Only one default (fallback) config per move-order type — one CC default,
				// one MO default, and so on. The row being updated is excluded, so
				// re-saving the config that already holds the flag is allowed.
				if (model.IsDefault)
				{
					var currentDefault = await MovementLetterNumberConfigDefaults
						.FindExistingDefaultAsync(_repo, model.MoveOrderType, model.ConfigId);
					if (currentDefault != null)
					{
						return new ResultViewModel
						{
							StatusCode = 400,
							Description = "Another configuration is already the default for this Move Order Type. Clear that one first."
						};
					}
				}

				model.Lastupdate = DateTimeOffset.UtcNow;
				return await _repo.UpdateAsync(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
