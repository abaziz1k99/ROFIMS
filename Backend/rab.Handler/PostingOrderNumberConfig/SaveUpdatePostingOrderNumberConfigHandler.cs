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
	public class SaveUpdatePostingOrderNumberConfigHandler : IRequestHandler<SaveUpdatePostingOrderNumberConfig, ResultViewModel>
	{
		private readonly IPostingOrderNumberConfig _repo;
		public SaveUpdatePostingOrderNumberConfigHandler(IPostingOrderNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdatePostingOrderNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				return await _repo.SaveUpdateAsync(request.expression, request.Model);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
