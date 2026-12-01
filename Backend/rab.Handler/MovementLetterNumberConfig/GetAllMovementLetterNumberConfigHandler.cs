using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using Queries.MovementLetterNumberConfig;

namespace Handler.MovementLetterNumberConfig
{
	public class GetAllMovementLetterNumberConfigHandler : IRequestHandler<GetAllMovementLetterNumberConfig, IQueryable<rab.Models.MovementLetterNumberConfig>>
	{
		private readonly IMovementLetterNumberConfig _repo;
		public GetAllMovementLetterNumberConfigHandler(IMovementLetterNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.MovementLetterNumberConfig>> Handle(GetAllMovementLetterNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				return await _repo.FindAllAsync();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
