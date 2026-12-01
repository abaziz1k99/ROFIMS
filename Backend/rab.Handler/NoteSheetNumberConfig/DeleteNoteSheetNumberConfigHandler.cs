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
	public class DeleteNoteSheetNumberConfigHandler : IRequestHandler<DeleteNoteSheetNumberConfig, ResultViewModel>
	{
		private readonly INoteSheetNumberConfig _repo;
		public DeleteNoteSheetNumberConfigHandler(INoteSheetNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(DeleteNoteSheetNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				return await _repo.DeleteAsync(x => x.ConfigId == request.ConfigId);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
