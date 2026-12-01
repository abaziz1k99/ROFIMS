using rab.Models;
using System;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.LeaveCardNumberConfig;

namespace Handler.LeaveCardNumberConfig
{
	public class SaveUpdateLeaveCardNumberConfigHandler : IRequestHandler<SaveUpdateLeaveCardNumberConfig, ResultViewModel>
	{
		private readonly ILeaveCardNumberConfig _repo;
		public SaveUpdateLeaveCardNumberConfigHandler(ILeaveCardNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateLeaveCardNumberConfig request, CancellationToken cancellationToken)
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
