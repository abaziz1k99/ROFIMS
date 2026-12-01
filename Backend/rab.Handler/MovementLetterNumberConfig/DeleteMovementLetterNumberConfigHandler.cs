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
	public class DeleteMovementLetterNumberConfigHandler : IRequestHandler<DeleteMovementLetterNumberConfig, ResultViewModel>
	{
		private readonly IMovementLetterNumberConfig _repo;
		public DeleteMovementLetterNumberConfigHandler(IMovementLetterNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(DeleteMovementLetterNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				return await _repo.DeleteAsync(x => x.ConfigId == request.ConfigId);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
