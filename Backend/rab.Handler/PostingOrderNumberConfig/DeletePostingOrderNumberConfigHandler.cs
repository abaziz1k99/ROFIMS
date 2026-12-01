using rab.Models;
using System;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.PostingOrderNumberConfig;

namespace Handler.PostingOrderNumberConfig
{
	public class DeletePostingOrderNumberConfigHandler : IRequestHandler<DeletePostingOrderNumberConfig, ResultViewModel>
	{
		private readonly IPostingOrderNumberConfig _repo;
		public DeletePostingOrderNumberConfigHandler(IPostingOrderNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(DeletePostingOrderNumberConfig request, CancellationToken cancellationToken)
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
