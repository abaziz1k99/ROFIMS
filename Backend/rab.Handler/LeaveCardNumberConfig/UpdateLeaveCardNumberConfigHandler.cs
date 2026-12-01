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
	public class UpdateLeaveCardNumberConfigHandler : IRequestHandler<UpdateLeaveCardNumberConfig, ResultViewModel>
	{
		private readonly ILeaveCardNumberConfig _repo;
		public UpdateLeaveCardNumberConfigHandler(ILeaveCardNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(UpdateLeaveCardNumberConfig request, CancellationToken cancellationToken)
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
