using rab.Models;
using System;
using System.Linq;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using ViewModels;
using Commands.MotherOrgOfficeHead;

namespace Handler.MotherOrgOfficeHead
{
	public class InsertMotherOrgOfficeHeadHandler : IRequestHandler<InsertMotherOrgOfficeHead, ResultViewModel>
	{
		private readonly Entity _db;
		public InsertMotherOrgOfficeHeadHandler(Entity db)
		{
			_db = db;
		}
		public async Task<ResultViewModel> Handle(InsertMotherOrgOfficeHead request, CancellationToken cancellationToken)
		{
			try
			{
				var model = request.Model;
				model.OrgHeadId = 0;
				model.CreatedDate = DateTimeOffset.UtcNow;
				model.Lastupdate = DateTimeOffset.UtcNow;

				// Reset detail IDs so EF generates them
				if (model.Units != null)
				{
					foreach (var u in model.Units)
					{
						u.Id = 0;
						u.OrgHeadId = 0;
					}
				}

				_db.MotherOrgOfficeHead.Add(model);
				await _db.SaveChangesAsync(cancellationToken);

				return new ResultViewModel { StatusCode = 200, Description = "Saved successfully." };
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
