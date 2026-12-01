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
	public class DeleteLeaveCardNumberConfigHandler : IRequestHandler<DeleteLeaveCardNumberConfig, ResultViewModel>
	{
		private readonly ILeaveCardNumberConfig _repo;
		public DeleteLeaveCardNumberConfigHandler(ILeaveCardNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(DeleteLeaveCardNumberConfig request, CancellationToken cancellationToken)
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
