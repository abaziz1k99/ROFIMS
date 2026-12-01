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
	public class GetMovementLetterNumberConfigOnConditionHandler : IRequestHandler<GetMovementLetterNumberConfigOnCondition, IQueryable<rab.Models.MovementLetterNumberConfig>>
	{
		private readonly IMovementLetterNumberConfig _repo;
		public GetMovementLetterNumberConfigOnConditionHandler(IMovementLetterNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.MovementLetterNumberConfig>> Handle(GetMovementLetterNumberConfigOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				return await _repo.FindByConditionAsync(request.expression);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
