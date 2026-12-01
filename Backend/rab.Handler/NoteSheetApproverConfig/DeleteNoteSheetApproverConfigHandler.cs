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
	public class DeleteNoteSheetApproverConfigHandler : IRequestHandler<DeleteNoteSheetApproverConfig, ResultViewModel>
	{
		private readonly INoteSheetApproverConfig _repo;
		public DeleteNoteSheetApproverConfigHandler(INoteSheetApproverConfig repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(DeleteNoteSheetApproverConfig request, CancellationToken cancellationToken)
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
