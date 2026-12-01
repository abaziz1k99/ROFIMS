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
	public class InsertPostingOrderNumberConfigHandler : IRequestHandler<InsertPostingOrderNumberConfig, ResultViewModel>
	{
		private readonly IPostingOrderNumberConfig _repo;
		public InsertPostingOrderNumberConfigHandler(IPostingOrderNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(InsertPostingOrderNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				var model = request.Model;
				model.ConfigId = 0;
				model.CurrentNumber = model.StartNumber - 1;
				model.CurrentYear = DateTimeOffset.UtcNow.Year;
				model.CurrentMonth = DateTimeOffset.UtcNow.Month;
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
