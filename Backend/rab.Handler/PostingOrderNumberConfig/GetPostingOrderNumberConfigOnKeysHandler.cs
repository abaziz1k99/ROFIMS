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
	public class GetPostingOrderNumberConfigOnKeysHandler : IRequestHandler<GetPostingOrderNumberConfigOnKeys, IQueryable<rab.Models.PostingOrderNumberConfig>>
	{
		private readonly IPostingOrderNumberConfig _repo;
		public GetPostingOrderNumberConfigOnKeysHandler(IPostingOrderNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.PostingOrderNumberConfig>> Handle(GetPostingOrderNumberConfigOnKeys request, CancellationToken cancellationToken)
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
