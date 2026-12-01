using rab.Models;
using System;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.OnulipiConfig;

namespace Handler.OnulipiConfig
{
	public class DeleteOnulipiConfigHandler : IRequestHandler<DeleteOnulipiConfig, ResultViewModel>
	{
		private readonly IOnulipiConfig _repo;
		public DeleteOnulipiConfigHandler(IOnulipiConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(DeleteOnulipiConfig request, CancellationToken cancellationToken)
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
