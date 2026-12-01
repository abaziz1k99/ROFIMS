using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using Queries.OnulipiConfig;

namespace Handler.OnulipiConfig
{
	public class GetOnulipiConfigOnKeysHandler : IRequestHandler<GetOnulipiConfigOnKeys, IQueryable<rab.Models.OnulipiConfig>>
	{
		private readonly IOnulipiConfig _repo;
		public GetOnulipiConfigOnKeysHandler(IOnulipiConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.OnulipiConfig>> Handle(GetOnulipiConfigOnKeys request, CancellationToken cancellationToken)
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
