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
	public class GetOnulipiConfigByPostingTypeHandler : IRequestHandler<GetOnulipiConfigByPostingType, IQueryable<rab.Models.OnulipiConfig>>
	{
		private readonly IOnulipiConfig _repo;
		public GetOnulipiConfigByPostingTypeHandler(IOnulipiConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.OnulipiConfig>> Handle(GetOnulipiConfigByPostingType request, CancellationToken cancellationToken)
		{
			return await _repo.FindByConditionAsync(x => x.PostingType == request.PostingType && x.Status);
		}
	}
}
