using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Commands.PermanentPostingMORecord;
using rab.Models;
using ViewModels;

namespace Handler.PermanentPostingMORecord
{
    public class DeletePermanentPostingMORecordHandler : IRequestHandler<DeletePermanentPostingMORecord, ResultViewModel>
    {
        private readonly Entity _db;
        private readonly IHttpContextAccessor _httpContext;

        public DeletePermanentPostingMORecordHandler(Entity db, IHttpContextAccessor httpContext)
        {
            _db = db;
            _httpContext = httpContext;
        }

        public async Task<ResultViewModel> Handle(DeletePermanentPostingMORecord request, CancellationToken cancellationToken)
        {
            var result = new ResultViewModel();
            try
            {
                // 1. Fetch the record
                var record = await _db.PermanentPostingMORecord
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (record == null)
                {
                    result.StatusCode = 404;
                    result.Description = "Record not found.";
                    return result;
                }

                // 2. ExMember check — block deletion if the posted-out employee is an ex-member
                if (record.PostedOutEmployeeId.HasValue)
                {
                    var empStatus = await _db.EmployeeInfo
                        .Where(e => e.EmployeeID == record.PostedOutEmployeeId.Value)
                        .Select(e => e.PostingStatus)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (empStatus == PostingStatus.ExMember)
                    {
                        result.StatusCode = 403;
                        result.Description = "Cannot delete — this person is an Ex-Member. Ex-Member records cannot be removed.";
                        return result;
                    }
                }

                var actionBy = CurrentUser();
                var actionDate = DateTimeOffset.UtcNow;

                // 3. Find any linked joinee detail (will be cascade-deleted)
                var joineeDetail = await _db.PermanentPostingJoineeDetail
                    .FirstOrDefaultAsync(j => j.PermanentPostingMORecordId == record.Id, cancellationToken);

                // 4. Log the joinee detail snapshot BEFORE deletion
                if (joineeDetail != null)
                {
                    _db.PermanentPostingJoineeDetailLog.Add(new PermanentPostingJoineeDetailLog
                    {
                        OriginalDetailId             = joineeDetail.Id,
                        Action                       = "Delete",
                        PermanentPostingMORecordId   = joineeDetail.PermanentPostingMORecordId,
                        IsAddedInNewJoineeDataEntry  = joineeDetail.IsAddedInNewJoineeDataEntry,
                        EmployeeId                   = joineeDetail.EmployeeId,
                        PrefixId                     = joineeDetail.PrefixId,
                        MotherOrgId                  = joineeDetail.MotherOrgId,
                        MotherOrgUnitId              = joineeDetail.MotherOrgUnitId,
                        MemberType                   = joineeDetail.MemberType,
                        Rank                         = joineeDetail.Rank,
                        Corps                        = joineeDetail.Corps,
                        Trade                        = joineeDetail.Trade,
                        ServiceId                    = joineeDetail.ServiceId,
                        PreviousRabId                = joineeDetail.PreviousRabId,
                        NameBangla                   = joineeDetail.NameBangla,
                        JoiningOrderNo               = joineeDetail.JoiningOrderNo,
                        JoiningOrderDate             = joineeDetail.JoiningOrderDate,
                        PossibleJoiningDate          = joineeDetail.PossibleJoiningDate,
                        JoiningOrderFilesReferences  = joineeDetail.JoiningOrderFilesReferences,
                        OriginalCreatedBy            = joineeDetail.CreatedBy,
                        OriginalCreatedDate          = joineeDetail.CreatedDate,
                        OriginalLastUpdatedBy        = joineeDetail.LastUpdatedBy,
                        OriginalLastupdate           = joineeDetail.Lastupdate,
                        ActionBy                     = actionBy,
                        ActionDate                   = actionDate
                    });
                }

                // 5. Log the MO record snapshot BEFORE deletion
                _db.PermanentPostingMORecordLog.Add(new PermanentPostingMORecordLog
                {
                    OriginalRecordId           = record.Id,
                    Action                     = "Delete",
                    RecordNo                   = record.RecordNo,
                    PostedOutEmployeeId        = record.PostedOutEmployeeId,
                    PostingUnitId              = record.PostingUnitId,
                    PostingOrderNo             = record.PostingOrderNo,
                    PostingOrderDate           = record.PostingOrderDate,
                    PossibleReleaseDate        = record.PossibleReleaseDate,
                    IsReliever                 = record.IsReliever,
                    RelieverNotGivenReason     = record.RelieverNotGivenReason,
                    IsTransferWithoutReliever  = record.IsTransferWithoutReliever,
                    RelieverEmployeeId         = record.RelieverEmployeeId,
                    NoteSheetClearance         = record.NoteSheetClearance,
                    NSClearanceDate            = record.NSClearanceDate,
                    ClearanceGiven             = record.ClearanceGiven,
                    ClearanceGivenDate         = record.ClearanceGivenDate,
                    OrderFormat                = record.OrderFormat,
                    PostingOrderFilesReferences = record.PostingOrderFilesReferences,
                    IsFinalPostedOut           = record.IsFinalPostedOut,
                    Status                     = record.Status,
                    OriginalCreatedBy          = record.CreatedBy,
                    OriginalCreatedDate        = record.CreatedDate,
                    OriginalLastUpdatedBy      = record.LastUpdatedBy,
                    OriginalLastupdate         = record.Lastupdate,
                    ActionBy                   = actionBy,
                    ActionDate                 = actionDate
                });

                // 6. Delete the record (cascade will remove linked joinee)
                _db.PermanentPostingMORecord.Remove(record);
                await _db.SaveChangesAsync(cancellationToken);

                result.StatusCode = 200;
                result.Description = joineeDetail != null
                    ? "Posted Out record and linked New Joining Person record deleted successfully."
                    : "Posted Out record deleted successfully.";
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Description = $"Delete failed. {ex.Message}";
            }
            return result;
        }

        private string CurrentUser() =>
            _httpContext.HttpContext?.User?.Identity?.Name ?? "system";
    }
}
