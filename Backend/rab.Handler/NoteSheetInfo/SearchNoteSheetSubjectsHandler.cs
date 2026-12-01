using MediatR;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Interfaces;
using Queries.NoteSheetInfo;

namespace Handler.NoteSheetInfo
{
    public class SearchNoteSheetSubjectsHandler : IRequestHandler<SearchNoteSheetSubjects, IEnumerable<string>>
    {
        private readonly INoteSheetInfo _repo;

        public SearchNoteSheetSubjectsHandler(INoteSheetInfo repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<string>> Handle(SearchNoteSheetSubjects request, CancellationToken cancellationToken)
        {
            var all = await _repo.FindAllAsync();
            var query = (request.Query ?? "").Trim().ToLowerInvariant();

            var subjects = all
                .Where(x => !x.IsDeleted && x.Subject != null)
                .Select(x => x.Subject)
                .Distinct()
                .AsEnumerable();

            if (!string.IsNullOrEmpty(query))
            {
                subjects = subjects.Where(s => s.ToLowerInvariant().Contains(query));
            }

            return subjects.Take(20).ToList();
        }
    }
}
