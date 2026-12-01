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
	public class UpdatePostingOrderNumberConfigHandler : IRequestHandler<UpdatePostingOrderNumberConfig, ResultViewModel>
	{
		private readonly IPostingOrderNumberConfig _repo;
		public UpdatePostingOrderNumberConfigHandler(IPostingOrderNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(UpdatePostingOrderNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				request.Model.Lastupdate = DateTimeOffset.UtcNow;
				return await _repo.UpdateAsync(request.Model);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
