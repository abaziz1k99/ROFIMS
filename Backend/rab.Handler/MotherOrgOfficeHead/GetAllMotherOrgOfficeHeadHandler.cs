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
	public class GetAllMotherOrgOfficeHeadHandler : IRequestHandler<GetAllMotherOrgOfficeHead, IQueryable<rab.Models.MotherOrgOfficeHead>>
	{
		private readonly Entity _db;
		public GetAllMotherOrgOfficeHeadHandler(Entity db)
		{
			_db = db;
		}
		public async Task<IQueryable<rab.Models.MotherOrgOfficeHead>> Handle(GetAllMotherOrgOfficeHead request, CancellationToken cancellationToken)
		{
			try
			{
				return _db.MotherOrgOfficeHead.Include(c => c.Units).AsNoTracking();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
