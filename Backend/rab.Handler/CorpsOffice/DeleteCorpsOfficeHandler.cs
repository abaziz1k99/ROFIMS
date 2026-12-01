using rab.Models;
using System;
using System.Linq;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using ViewModels;
using Commands.CorpsOffice;

namespace Handler.CorpsOffice
{
	public class DeleteCorpsOfficeHandler : IRequestHandler<DeleteCorpsOffice, ResultViewModel>
	{
		private readonly Entity _db;
		public DeleteCorpsOfficeHandler(Entity db)
		{
			_db = db;
		}
		public async Task<ResultViewModel> Handle(DeleteCorpsOffice request, CancellationToken cancellationToken)
		{
			try
			{
				var existing = await _db.CorpsOffice
					.Include(c => c.AssignedCorps)
					.Include(c => c.AssignedMemberTypes)
					.FirstOrDefaultAsync(c => c.CorpsOfficeId == request.CorpsOfficeId, cancellationToken);

				if (existing == null)
					return new ResultViewModel { StatusCode = 404, Description = "Corps Office not found." };

				// Detail rows are removed via cascade, but remove explicitly for clarity/safety.
				_db.CorpsOfficeAssignedCorps.RemoveRange(existing.AssignedCorps);
				_db.CorpsOfficeAssignedMemberType.RemoveRange(existing.AssignedMemberTypes);
				_db.CorpsOffice.Remove(existing);
				await _db.SaveChangesAsync(cancellationToken);

				return new ResultViewModel { StatusCode = 200, Description = "Deleted successfully." };
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
