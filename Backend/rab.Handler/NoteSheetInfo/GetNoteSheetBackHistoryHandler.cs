using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Interfaces;
using rab.Models;
using Queries.NoteSheetInfo;

namespace Handler.NoteSheetInfo
{
    public class GetNoteSheetBackHistoryHandler : IRequestHandler<GetNoteSheetBackHistory, IEnumerable<NoteSheetBackHistory>>
    {
        private readonly INoteSheetBackHistory inoteSheetBackHistory;

        public GetNoteSheetBackHistoryHandler(INoteSheetBackHistory inoteSheetBackHistory)
        {
            this.inoteSheetBackHistory = inoteSheetBackHistory;
        }

        public async Task<IEnumerable<NoteSheetBackHistory>> Handle(GetNoteSheetBackHistory request, CancellationToken cancellationToken)
        {
            var result = await inoteSheetBackHistory.FindByConditionAsync(x => x.NoteSheetId == request.NoteSheetId);
            return result.OrderByDescending(x => x.BackedDate).ToList();
        }
    }
}
