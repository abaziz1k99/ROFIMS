using rab.Models;
using System;
using System.Linq;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using ViewModels;
using Commands.MotherOrgOfficeHead;

namespace Handler.MotherOrgOfficeHead
{
	public class UpdateMotherOrgOfficeHeadHandler : IRequestHandler<UpdateMotherOrgOfficeHead, ResultViewModel>
	{
		private readonly Entity _db;
		public UpdateMotherOrgOfficeHeadHandler(Entity db)
		{
			_db = db;
		}
		public async Task<ResultViewModel> Handle(UpdateMotherOrgOfficeHead request, CancellationToken cancellationToken)
		{
			try
			{
				var model = request.Model;
				var existing = await _db.MotherOrgOfficeHead
					.Include(c => c.Units)
					.FirstOrDefaultAsync(c => c.OrgHeadId == model.OrgHeadId, cancellationToken);

				if (existing == null)
					return new ResultViewModel { StatusCode = 404, Description = "Office head not found." };

				existing.MotherOrgId = model.MotherOrgId;
				existing.HeadNameEN = model.HeadNameEN;
				existing.HeadNameBN = model.HeadNameBN;
				existing.Status = model.Status;
				existing.LastUpdatedBy = model.LastUpdatedBy;
				existing.Lastupdate = DateTimeOffset.UtcNow;

				// Remove old units, add new ones
				_db.MotherOrgOfficeHeadUnit.RemoveRange(existing.Units);

				if (model.Units != null)
				{
					foreach (var u in model.Units)
					{
						existing.Units.Add(new MotherOrgOfficeHeadUnit
						{
							OrgHeadId = existing.OrgHeadId,
							UnitOrgId = u.UnitOrgId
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
