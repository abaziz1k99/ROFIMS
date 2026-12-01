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
	public class InsertOnulipiConfigHandler : IRequestHandler<InsertOnulipiConfig, ResultViewModel>
	{
		private readonly IOnulipiConfig _repo;
		public InsertOnulipiConfigHandler(IOnulipiConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(InsertOnulipiConfig request, CancellationToken cancellationToken)
		{
			try
			{
				var model = request.Model;
				model.ConfigId = 0;
				model.CreatedDate = DateTimeOffset.UtcNow;
				model.Lastupdate = DateTimeOffset.UtcNow;
				return await _repo.SaveAsync(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
