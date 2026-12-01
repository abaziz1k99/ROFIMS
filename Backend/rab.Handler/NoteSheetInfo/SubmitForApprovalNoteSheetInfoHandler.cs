using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Interfaces;
using ViewModels;
using Commands.NoteSheetInfo;
using Handler.Common;
using rab.Model.Enums;

namespace Handler.NoteSheetInfo
{
    public class SubmitForApprovalNoteSheetInfoHandler : IRequestHandler<SubmitForApprovalNoteSheetInfo, ResultViewModel>
    {
        private readonly INoteSheetInfo inotesheetinfo;
        private readonly INoteSheetApprovalNotifier _approvalNotifier;
        private readonly IMediator _mediator;

        public SubmitForApprovalNoteSheetInfoHandler(INoteSheetInfo inotesheetinfo, INoteSheetApprovalNotifier approvalNotifier, IMediator mediator)
        {
            this.inotesheetinfo = inotesheetinfo;
            _approvalNotifier = approvalNotifier;
            _mediator = mediator;
        }

        public async Task<ResultViewModel> Handle(SubmitForApprovalNoteSheetInfo request, CancellationToken cancellationToken)
        {
            var list   = await inotesheetinfo.FindByConditionAsync(x => x.NoteSheetId == request.NoteSheetId);
            var entity = list.FirstOrDefault();
            if (entity == null)
                return new ResultViewModel { StatusCode = 404, Description = "Note sheet not found." };

            if (entity.CurrentStatus != NoteSheetCurrentStatus.Draft)
                return new ResultViewModel { StatusCode = 400, Description = "Only draft note sheets can be submitted." };

            var now = DateTimeOffset.UtcNow;

            entity.CurrentStatus     = NoteSheetCurrentStatus.Initiator;
            entity.InitiatorStatus   = ApprovalStatus.Pending;
            entity.IsCurrentlyBacked = false;
            entity.LastUpdatedBy     = request.LastUpdatedBy;
            entity.Lastupdate        = now;

            // Freeze the preparer's identity when the note-sheet leaves draft. The
            // Prepared By block always shows, so it must not drift after submission.
            if (entity.PreparedByEmployeeId is int pbId && pbId > 0)
                entity.PreparedBySignatorySnapshot = await SignatorySnapshotHelper.BuildJsonAsync(_mediator, pbId, now, cancellationToken);

            var result = await inotesheetinfo.UpdateAsync(entity);

            // Best-effort: notify the initiator that a system-generate note sheet awaits their approval.
            // (Manual note sheets keep the old behaviour — no auto-notification.)
            if (result.StatusCode == 200 && entity.NoteSheetOperationType == NoteSheetOperationType.SystemGenerate)
            {
                try { await _approvalNotifier.NotifyCurrentApproverAsync(entity); } catch { /* notification is non-critical */ }
            }

            return result;
        }
    }
}
