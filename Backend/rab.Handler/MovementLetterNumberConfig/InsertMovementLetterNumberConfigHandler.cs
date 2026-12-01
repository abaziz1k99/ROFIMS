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
	public class InsertMovementLetterNumberConfigHandler : IRequestHandler<InsertMovementLetterNumberConfig, ResultViewModel>
	{
		private readonly IMovementLetterNumberConfig _repo;
		public InsertMovementLetterNumberConfigHandler(IMovementLetterNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(InsertMovementLetterNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				var model = request.Model;

				// One config per (RAB unit, move-order type). Catch the clash here so the
				// UI gets a readable message instead of a raw unique-constraint failure.
				var moveOrderType = model.MoveOrderType;
				var rabUnitId = model.RABUnitId;
				var existing = await _repo.FindByConditionAsync(
					x => x.MoveOrderType == moveOrderType && x.RABUnitId == rabUnitId);
				if (existing.Any())
				{
					return new ResultViewModel
					{
						StatusCode = 400,
						Description = rabUnitId.HasValue
							? "A configuration for this RAB Unit and Move Order Type already exists."
							: "A global configuration for this Move Order Type already exists."
					};
				}

				// Only one default (fallback) config per move-order type — one CC default,
				// one MO default, and so on. Rejected here so the user is told which
				// config already holds it instead of hitting the unique index.
				if (model.IsDefault)
				{
					var currentDefault = await MovementLetterNumberConfigDefaults
						.FindExistingDefaultAsync(_repo, moveOrderType, 0);
					if (currentDefault != null)
					{
						return new ResultViewModel
						{
							StatusCode = 400,
							Description = "Another configuration is already the default for this Move Order Type. Clear that one first."
						};
					}
				}

				model.ConfigId = 0;
				model.CurrentNumber = model.StartNumber - 1;
				model.CurrentYear = DateTimeOffset.UtcNow.Year;
				model.CurrentMonth = DateTimeOffset.UtcNow.Month;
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
