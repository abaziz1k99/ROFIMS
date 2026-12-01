using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Queries.NoteSheetInfo;
using Interfaces;
using rab.Model.Enums;
using rab.Models;

namespace Handler.NoteSheetInfo
{
    /// <summary>
    /// Returns only the system-generate note sheets where the given employee is the CURRENT
    /// pending approver. The stage filter runs in SQL; the "is it waiting on me" check needs
    /// the RecommendersJson parsed, so it runs in memory (same approach as the approve handler).
    /// </summary>
    public class GetNoteSheetMyPendingHandler : IRequestHandler<GetNoteSheetMyPending, IQueryable<rab.Models.NoteSheetInfo>>
    {
        private readonly INoteSheetInfo inotesheetinfo;

        public GetNoteSheetMyPendingHandler(INoteSheetInfo inotesheetinfo)
        {
            this.inotesheetinfo = inotesheetinfo;
        }

        public async Task<IQueryable<rab.Models.NoteSheetInfo>> Handle(GetNoteSheetMyPending request, CancellationToken cancellationToken)
        {
            if (request.EmployeeId <= 0)
                return new List<rab.Models.NoteSheetInfo>().AsQueryable();

            var type = request.NoteSheetType;
            var hasType = !string.IsNullOrWhiteSpace(type);

            var candidates = (await inotesheetinfo.FindByConditionAsync(x =>
                    !x.IsDeleted
                    && x.NoteSheetOperationType == NoteSheetOperationType.SystemGenerate
                    && (x.CurrentStatus == NoteSheetCurrentStatus.Initiator
                        || x.CurrentStatus == NoteSheetCurrentStatus.Recommender
                        || x.CurrentStatus == NoteSheetCurrentStatus.FinalApproval)
                    && (!hasType || x.NoteSheetType == type)))
                .OrderByDescending(x => x.NoteSheetId)
                .ToList();

            var mine = candidates.Where(x => IsWaitingOnMe(x, request.EmployeeId)).ToList();
            return mine.AsQueryable();
        }

        /// <summary>True when the note sheet's current pending approver is this employee.</summary>
        private static bool IsWaitingOnMe(rab.Models.NoteSheetInfo x, int employeeId)
        {
            switch (x.CurrentStatus)
            {
                case NoteSheetCurrentStatus.Initiator:
                    return x.InitiatorId == employeeId && x.InitiatorStatus == ApprovalStatus.Pending;
                case NoteSheetCurrentStatus.FinalApproval:
                    return x.FinalApprovalId == employeeId && x.FinalApprovalStatus == ApprovalStatus.Pending;
                case NoteSheetCurrentStatus.Recommender:
                    var pending = ParseRecommenders(x.RecommendersJson)
                        .OrderBy(r => r.RecomenderNo)
                        .FirstOrDefault(r => r.RecomenderStatus == ApprovalStatus.Pending);
                    return pending != null && pending.RecomenderId == employeeId;
                default:
                    return false;
            }
        }

        private static List<RecommenderJson> ParseRecommenders(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<RecommenderJson>();
            try { return JsonSerializer.Deserialize<List<RecommenderJson>>(json) ?? new List<RecommenderJson>(); }
            catch { return new List<RecommenderJson>(); }
        }
    }
}
