using rab.Models;
using System;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.NoteSheetApproverConfig;

namespace Handler.NoteSheetApproverConfig
{
	public class SaveUpdateNoteSheetApproverConfigHandler : IRequestHandler<SaveUpdateNoteSheetApproverConfig, ResultViewModel>
	{
		private readonly INoteSheetApproverConfig _repo;
		public SaveUpdateNoteSheetApproverConfigHandler(INoteSheetApproverConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateNoteSheetApproverConfig request, CancellationToken cancellationToken)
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
