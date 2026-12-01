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
	public class GetLeaveCardNumberConfigOnKeysHandler : IRequestHandler<GetLeaveCardNumberConfigOnKeys, IQueryable<rab.Models.LeaveCardNumberConfig>>
	{
		private readonly ILeaveCardNumberConfig _repo;
		public GetLeaveCardNumberConfigOnKeysHandler(ILeaveCardNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.LeaveCardNumberConfig>> Handle(GetLeaveCardNumberConfigOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				return await _repo.FindByConditionAsync(x => x.ConfigId == request.ConfigId);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
