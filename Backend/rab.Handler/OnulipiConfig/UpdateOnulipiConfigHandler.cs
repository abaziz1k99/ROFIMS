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
	public class UpdateOnulipiConfigHandler : IRequestHandler<UpdateOnulipiConfig, ResultViewModel>
	{
		private readonly IOnulipiConfig _repo;
		public UpdateOnulipiConfigHandler(IOnulipiConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(UpdateOnulipiConfig request, CancellationToken cancellationToken)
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
