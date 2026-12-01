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
	public class UpdateCorpsOfficeHandler : IRequestHandler<UpdateCorpsOffice, ResultViewModel>
	{
		private readonly Entity _db;
		public UpdateCorpsOfficeHandler(Entity db)
		{
			_db = db;
		}
		public async Task<ResultViewModel> Handle(UpdateCorpsOffice request, CancellationToken cancellationToken)
		{
			try
			{
				var model = request.Model;
				var existing = await _db.CorpsOffice
					.Include(c => c.AssignedCorps)
					.Include(c => c.AssignedMemberTypes)
					.FirstOrDefaultAsync(c => c.CorpsOfficeId == model.CorpsOfficeId, cancellationToken);

				if (existing == null)
					return new ResultViewModel { StatusCode = 404, Description = "Corps Office not found." };

				existing.OrgId = model.OrgId;
				existing.Authorization = model.Authorization;
				existing.OfficeNameEN = model.OfficeNameEN;
				existing.OfficeNameBN = model.OfficeNameBN;
				existing.Status = model.Status;
				existing.LastUpdatedBy = model.LastUpdatedBy;
				existing.Lastupdate = DateTimeOffset.UtcNow;

				// Remove old assigned corps, add the new set
				_db.CorpsOfficeAssignedCorps.RemoveRange(existing.AssignedCorps);

				if (model.AssignedCorps != null)
				{
					foreach (var d in model.AssignedCorps)
					{
						existing.AssignedCorps.Add(new CorpsOfficeAssignedCorps
						{
							CorpsOfficeId = existing.CorpsOfficeId,
							CorpsCodeId = d.CorpsCodeId
						});
					}
				}

				// Remove old assigned member types, add the new set
				_db.CorpsOfficeAssignedMemberType.RemoveRange(existing.AssignedMemberTypes);

				if (model.AssignedMemberTypes != null)
				{
					foreach (var d in model.AssignedMemberTypes)
					{
						existing.AssignedMemberTypes.Add(new CorpsOfficeAssignedMemberType
						{
							CorpsOfficeId = existing.CorpsOfficeId,
							MemberTypeId = d.MemberTypeId
						});
					}
				}

				await _db.SaveChangesAsync(cancellationToken);
				return new ResultViewModel { StatusCode = 200, Description = "Updated successfully." };
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
