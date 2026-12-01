using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using Queries.LeaveCardNumberConfig;

namespace Handler.LeaveCardNumberConfig
{
	public class GetAllLeaveCardNumberConfigHandler : IRequestHandler<GetAllLeaveCardNumberConfig, IQueryable<rab.Models.LeaveCardNumberConfig>>
	{
		private readonly ILeaveCardNumberConfig _repo;
		public GetAllLeaveCardNumberConfigHandler(ILeaveCardNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.LeaveCardNumberConfig>> Handle(GetAllLeaveCardNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				return await _repo.FindAllAsync();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
