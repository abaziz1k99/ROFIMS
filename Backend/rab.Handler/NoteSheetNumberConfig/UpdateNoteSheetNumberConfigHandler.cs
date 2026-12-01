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
	public class UpdateNoteSheetNumberConfigHandler : IRequestHandler<UpdateNoteSheetNumberConfig, ResultViewModel>
	{
		private readonly INoteSheetNumberConfig _repo;
		public UpdateNoteSheetNumberConfigHandler(INoteSheetNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(UpdateNoteSheetNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				request.Model.Lastupdate = DateTimeOffset.UtcNow;
				return await _repo.UpdateAsync(request.Model);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
