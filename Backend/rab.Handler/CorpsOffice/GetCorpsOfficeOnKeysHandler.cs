using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using Queries.CorpsOffice;

namespace Handler.CorpsOffice
{
	public class GetCorpsOfficeOnKeysHandler : IRequestHandler<GetCorpsOfficeOnKeys, IQueryable<rab.Models.CorpsOffice>>
	{
		private readonly Entity _db;
		public GetCorpsOfficeOnKeysHandler(Entity db)
		{
			_db = db;
		}
		public async Task<IQueryable<rab.Models.CorpsOffice>> Handle(GetCorpsOfficeOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				return _db.CorpsOffice
					.Include(c => c.AssignedCorps)
					.Include(c => c.AssignedMemberTypes)
					.Where(c => c.CorpsOfficeId == request.CorpsOfficeId)
					.AsNoTracking();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
