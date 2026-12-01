using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Interfaces;
using Commands.PermanentPostingMORecord;
using rab.Models;
using ViewModels;

namespace Handler.PermanentPostingMORecord
{
    public class SaveUpdatePermanentPostingMORecordHandler : IRequestHandler<SaveUpdatePermanentPostingMORecord, ResultViewModel>
    {
        private readonly IPermanentPostingMORecord _repo;
        private readonly Entity _db;
        private readonly IHttpContextAccessor _httpContext;

        public SaveUpdatePermanentPostingMORecordHandler(
            IPermanentPostingMORecord repo,
            Entity db,
            IHttpContextAccessor httpContext)
        {
            _repo = repo;
            _db = db;
            _httpContext = httpContext;
        }

        public async Task<ResultViewModel> Handle(SaveUpdatePermanentPostingMORecord request, CancellationToken cancellationToken)
        {
            try
            {
                // If updating (Id > 0), log the current state BEFORE overwrite
                if (request.Model.Id > 0)
                {
                    var existing = await _db.PermanentPostingMORecord
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == request.Model.Id, cancellationToken);

                    if (existing != null)
                    {
                        var actionBy = _httpContext.HttpContext?.User?.Identity?.Name ?? "system";

                        _db.PermanentPostingMORecordLog.Add(new PermanentPostingMORecordLog
                        {
                            OriginalRecordId           = existing.Id,
                            Action                     = "Update",
                            RecordNo                   = existing.RecordNo,
                            PostedOutEmployeeId        = existing.PostedOutEmployeeId,
                            PostingUnitId              = existing.PostingUnitId,
                            PostingOrderNo             = existing.PostingOrderNo,
                            PostingOrderDate           = existing.PostingOrderDate,
                            PossibleReleaseDate        = existing.PossibleReleaseDate,
                            IsReliever                 = existing.IsReliever,
                            RelieverNotGivenReason     = existing.RelieverNotGivenReason,
                            IsTransferWithoutReliever  = existing.IsTransferWithoutReliever,
                            RelieverEmployeeId         = existing.RelieverEmployeeId,
                            NoteSheetClearance         = existing.NoteSheetClearance,
                            NSClearanceDate            = existing.NSClearanceDate,
                            ClearanceGiven             = existing.ClearanceGiven,
                            ClearanceGivenDate         = existing.ClearanceGivenDate,
                            OrderFormat                = existing.OrderFormat,
                            PostingOrderFilesReferences = existing.PostingOrderFilesReferences,
                            IsFinalPostedOut           = existing.IsFinalPostedOut,
                            Status                     = existing.Status,
                            OriginalCreatedBy          = existing.CreatedBy,
                            OriginalCreatedDate        = existing.CreatedDate,
                            OriginalLastUpdatedBy      = existing.LastUpdatedBy,
                            OriginalLastupdate         = existing.Lastupdate,
                            ActionBy                   = actionBy,
                            ActionDate                 = DateTimeOffset.UtcNow
                        });

                        await _db.SaveChangesAsync(cancellationToken);
                    }
                }

                // Proceed with the actual save/update via repository
                return await _repo.SaveUpdateAsync(request.expression, request.Model);
            }
            catch (Exception) { throw; }
        }
    }
}
