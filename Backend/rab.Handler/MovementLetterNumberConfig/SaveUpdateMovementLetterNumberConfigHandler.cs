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
	public class SaveUpdateMovementLetterNumberConfigHandler : IRequestHandler<SaveUpdateMovementLetterNumberConfig, ResultViewModel>
	{
		private readonly IMovementLetterNumberConfig _repo;
		public SaveUpdateMovementLetterNumberConfigHandler(IMovementLetterNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateMovementLetterNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				return await _repo.SaveUpdateAsync(request.expression, request.Model);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
