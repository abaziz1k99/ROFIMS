using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using Queries.MotherOrgOfficeHead;

namespace Handler.MotherOrgOfficeHead
{
	public class GetMotherOrgOfficeHeadOnConditionHandler : IRequestHandler<GetMotherOrgOfficeHeadOnCondition, IQueryable<rab.Models.MotherOrgOfficeHead>>
	{
		private readonly Entity _db;
		public GetMotherOrgOfficeHeadOnConditionHandler(Entity db)
		{
			_db = db;
		}
		public async Task<IQueryable<rab.Models.MotherOrgOfficeHead>> Handle(GetMotherOrgOfficeHeadOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				return _db.MotherOrgOfficeHead.Include(c => c.Units).Where(request.expression).AsNoTracking();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
