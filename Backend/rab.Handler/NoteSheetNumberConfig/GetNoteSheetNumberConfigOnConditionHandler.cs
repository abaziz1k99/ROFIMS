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
	public class GetNoteSheetNumberConfigOnConditionHandler : IRequestHandler<GetNoteSheetNumberConfigOnCondition, IQueryable<rab.Models.NoteSheetNumberConfig>>
	{
		private readonly INoteSheetNumberConfig _repo;
		public GetNoteSheetNumberConfigOnConditionHandler(INoteSheetNumberConfig repo)
		{
			_repo = repo;
		}
		public async Task<IQueryable<rab.Models.NoteSheetNumberConfig>> Handle(GetNoteSheetNumberConfigOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				return await _repo.FindByConditionAsync(request.expression);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
