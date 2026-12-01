using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using Queries.PostingOrderNumberConfig;

namespace Handler.PostingOrderNumberConfig
{
	public class GetPostingOrderNumberConfigOnConditionHandler : IRequestHandler<GetPostingOrderNumberConfigOnCondition, IQueryable<rab.Models.PostingOrderNumberConfig>>
	{
		private readonly IPostingOrderNumberConfig _repo;
		public GetPostingOrderNumberConfigOnConditionHandler(IPostingOrderNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.PostingOrderNumberConfig>> Handle(GetPostingOrderNumberConfigOnCondition request, CancellationToken cancellationToken)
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
