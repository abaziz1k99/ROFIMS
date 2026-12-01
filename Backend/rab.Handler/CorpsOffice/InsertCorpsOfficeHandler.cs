using rab.Models;
using System;
using System.Linq;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using ViewModels;
using Commands.CorpsOffice;

namespace Handler.CorpsOffice
{
	public class InsertCorpsOfficeHandler : IRequestHandler<InsertCorpsOffice, ResultViewModel>
	{
		private readonly Entity _db;
		public InsertCorpsOfficeHandler(Entity db)
		{
			_db = db;
		}
		public async Task<ResultViewModel> Handle(InsertCorpsOffice request, CancellationToken cancellationToken)
		{
			try
			{
				var model = request.Model;
				model.CorpsOfficeId = 0;
				model.CreatedDate = DateTimeOffset.UtcNow;
				model.Lastupdate = DateTimeOffset.UtcNow;

				// Reset detail IDs so EF generates them
				if (model.AssignedCorps != null)
				{
					foreach (var d in model.AssignedCorps)
					{
						d.DetailId = 0;
						d.CorpsOfficeId = 0;
					}
				}

				if (model.AssignedMemberTypes != null)
				{
					foreach (var d in model.AssignedMemberTypes)
					{
						d.DetailId = 0;
						d.CorpsOfficeId = 0;
					}
				}

				_db.CorpsOffice.Add(model);
				await _db.SaveChangesAsync(cancellationToken);

				return new ResultViewModel { StatusCode = 200, Description = "Saved successfully.", Data = model };
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
