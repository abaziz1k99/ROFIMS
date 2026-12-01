using rab.Models;
using System;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.NoteSheetNumberConfig;

namespace Handler.NoteSheetNumberConfig
{
	public class InsertNoteSheetNumberConfigHandler : IRequestHandler<InsertNoteSheetNumberConfig, ResultViewModel>
	{
		private readonly INoteSheetNumberConfig _repo;
		public InsertNoteSheetNumberConfigHandler(INoteSheetNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(InsertNoteSheetNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				var model = request.Model;
				model.ConfigId = 0;
				model.CurrentNumber = model.StartNumber - 1;
				model.CurrentYear = DateTimeOffset.UtcNow.Year;
				model.CurrentMonth = DateTimeOffset.UtcNow.Month;
				model.CreatedDate = DateTimeOffset.UtcNow;
				model.Lastupdate = DateTimeOffset.UtcNow;
				return await _repo.SaveAsync(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
