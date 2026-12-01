using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.MovementInfo;

namespace Handler.MovementInfo
{
	public class GetMovementInfoOnKeysHandler : IRequestHandler<GetMovementInfoOnKeys, IQueryable<rab.Models.MovementInfo>>
	{
		private readonly IMovementInfo imovementinfo;
		private readonly Entity _db;
		public GetMovementInfoOnKeysHandler(IMovementInfo _imovementinfo, Entity db)
		{
			imovementinfo = _imovementinfo;
			_db = db;
		}
		public async Task<IQueryable<rab.Models.MovementInfo>> Handle(GetMovementInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imovementinfo.FindByConditionAsync(x=> x.MovementId == request.MovementId);
				var list = data.ToList();
				await MovementMembershipSideEffects.HydrateEmployeeIdsAsync(_db, list, cancellationToken);
				return list.AsQueryable();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
