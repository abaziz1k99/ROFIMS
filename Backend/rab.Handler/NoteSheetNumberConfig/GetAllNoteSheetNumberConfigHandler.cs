using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using Queries.NoteSheetNumberConfig;

namespace Handler.NoteSheetNumberConfig
{
	public class GetAllNoteSheetNumberConfigHandler : IRequestHandler<GetAllNoteSheetNumberConfig, IQueryable<rab.Models.NoteSheetNumberConfig>>
	{
		private readonly INoteSheetNumberConfig _repo;
		public GetAllNoteSheetNumberConfigHandler(INoteSheetNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.NoteSheetNumberConfig>> Handle(GetAllNoteSheetNumberConfig request, CancellationToken cancellationToken)
		{
			try
			{
				return await _repo.FindAllAsync();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
