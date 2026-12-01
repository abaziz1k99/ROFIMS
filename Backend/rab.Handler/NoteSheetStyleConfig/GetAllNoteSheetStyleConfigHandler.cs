using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using Queries.NoteSheetStyleConfig;

namespace Handler.NoteSheetStyleConfig
{
	public class GetAllNoteSheetStyleConfigHandler : IRequestHandler<GetAllNoteSheetStyleConfig, IQueryable<rab.Models.NoteSheetStyleConfig>>
	{
		private readonly INoteSheetStyleConfig _repo;
		public GetAllNoteSheetStyleConfigHandler(INoteSheetStyleConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.NoteSheetStyleConfig>> Handle(GetAllNoteSheetStyleConfig request, CancellationToken cancellationToken)
		{
			return await _repo.FindAllAsync();
		}
	}
}
