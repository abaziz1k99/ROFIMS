using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.MovementInfo;

namespace Handler.MovementInfo
{
	public class GetMovementInfoOnConditionHandler : IRequestHandler<GetMovementInfoOnCondition, IQueryable<rab.Models.MovementInfo>>
	{
		private readonly IMovementInfo imovementinfo;
		private readonly Entity _db;
		public GetMovementInfoOnConditionHandler(IMovementInfo _imovementinfo, Entity db)
		{
			imovementinfo = _imovementinfo;
			_db = db;
		}
		public async Task<IQueryable<rab.Models.MovementInfo>> Handle(GetMovementInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imovementinfo.FindByConditionAsync(request.expression);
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
