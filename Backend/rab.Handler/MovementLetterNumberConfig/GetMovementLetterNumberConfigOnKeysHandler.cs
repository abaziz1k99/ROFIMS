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
	public class GetMovementLetterNumberConfigOnKeysHandler : IRequestHandler<GetMovementLetterNumberConfigOnKeys, IQueryable<rab.Models.MovementLetterNumberConfig>>
	{
		private readonly IMovementLetterNumberConfig _repo;
		public GetMovementLetterNumberConfigOnKeysHandler(IMovementLetterNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.MovementLetterNumberConfig>> Handle(GetMovementLetterNumberConfigOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				return await _repo.FindByConditionAsync(x => x.ConfigId == request.ConfigId);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
