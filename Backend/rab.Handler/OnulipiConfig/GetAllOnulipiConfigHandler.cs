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
	public class GetAllOnulipiConfigHandler : IRequestHandler<GetAllOnulipiConfig, IQueryable<rab.Models.OnulipiConfig>>
	{
		private readonly IOnulipiConfig _repo;
		public GetAllOnulipiConfigHandler(IOnulipiConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.OnulipiConfig>> Handle(GetAllOnulipiConfig request, CancellationToken cancellationToken)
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
