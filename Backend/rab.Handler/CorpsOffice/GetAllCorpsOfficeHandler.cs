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
	public class GetAllCorpsOfficeHandler : IRequestHandler<GetAllCorpsOffice, IQueryable<rab.Models.CorpsOffice>>
	{
		private readonly Entity _db;
		public GetAllCorpsOfficeHandler(Entity db)
		{
			_db = db;
		}
		public async Task<IQueryable<rab.Models.CorpsOffice>> Handle(GetAllCorpsOffice request, CancellationToken cancellationToken)
		{
			try
			{
				return _db.CorpsOffice
					.Include(c => c.AssignedCorps)
					.Include(c => c.AssignedMemberTypes)
					.AsNoTracking();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
