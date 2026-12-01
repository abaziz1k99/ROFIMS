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
	public class GetAllPostingOrderNumberConfigHandler : IRequestHandler<GetAllPostingOrderNumberConfig, IQueryable<rab.Models.PostingOrderNumberConfig>>
	{
		private readonly IPostingOrderNumberConfig _repo;
		public GetAllPostingOrderNumberConfigHandler(IPostingOrderNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.PostingOrderNumberConfig>> Handle(GetAllPostingOrderNumberConfig request, CancellationToken cancellationToken)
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
