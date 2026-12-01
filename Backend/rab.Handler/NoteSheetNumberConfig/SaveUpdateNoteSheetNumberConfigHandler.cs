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
	public class SaveUpdateNoteSheetNumberConfigHandler : IRequestHandler<SaveUpdateNoteSheetNumberConfig, ResultViewModel>
	{
		private readonly INoteSheetNumberConfig _repo;
		public SaveUpdateNoteSheetNumberConfigHandler(INoteSheetNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateNoteSheetNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				return await _repo.SaveUpdateAsync(request.expression, request.Model);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
