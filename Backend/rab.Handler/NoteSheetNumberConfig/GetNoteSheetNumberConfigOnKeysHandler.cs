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
	public class GetNoteSheetNumberConfigOnKeysHandler : IRequestHandler<GetNoteSheetNumberConfigOnKeys, IQueryable<rab.Models.NoteSheetNumberConfig>>
	{
		private readonly INoteSheetNumberConfig _repo;
		public GetNoteSheetNumberConfigOnKeysHandler(INoteSheetNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.NoteSheetNumberConfig>> Handle(GetNoteSheetNumberConfigOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				return await _repo.FindByConditionAsync(x => x.ConfigId == request.ConfigId);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
