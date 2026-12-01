using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Commands.PermanentPostingJoineeDetail;
using rab.Models;
using ViewModels;

namespace Handler.PermanentPostingJoineeDetail
{
    public class DeletePermanentPostingJoineeDetailHandler : IRequestHandler<DeletePermanentPostingJoineeDetail, ResultViewModel>
    {
        private readonly Entity _db;
        private readonly IHttpContextAccessor _httpContext;

        public DeletePermanentPostingJoineeDetailHandler(Entity db, IHttpContextAccessor httpContext)
        {
            _db = db;
            _httpContext = httpContext;
        }

        public async Task<ResultViewModel> Handle(DeletePermanentPostingJoineeDetail request, CancellationToken ct)
        {
            var result = new ResultViewModel();
            try
            {
                var detail = await _db.PermanentPostingJoineeDetail
                    .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

                if (detail == null)
                {
                    result.StatusCode = 404;
                    result.Description = "Joinee detail record not found.";
                    return result;
                }

                var actionBy = CurrentUser();
                var actionDate = DateTimeOffset.UtcNow;

                // Log the snapshot BEFORE deletion
                _db.PermanentPostingJoineeDetailLog.Add(new PermanentPostingJoineeDetailLog
                {
                    OriginalDetailId             = detail.Id,
                    Action                       = "Delete",
                    PermanentPostingMORecordId   = detail.PermanentPostingMORecordId,
                    IsAddedInNewJoineeDataEntry  = detail.IsAddedInNewJoineeDataEntry,
                    EmployeeId                   = detail.EmployeeId,
                    PrefixId                     = detail.PrefixId,
                    MotherOrgId                  = detail.MotherOrgId,
                    MotherOrgUnitId              = detail.MotherOrgUnitId,
                    MemberType                   = detail.MemberType,
                    Rank                         = detail.Rank,
                    Corps                        = detail.Corps,
                    Trade                        = detail.Trade,
                    ServiceId                    = detail.ServiceId,
                    PreviousRabId                = detail.PreviousRabId,
                    NameBangla                   = detail.NameBangla,
                    JoiningOrderNo               = detail.JoiningOrderNo,
                    JoiningOrderDate             = detail.JoiningOrderDate,
                    PossibleJoiningDate          = detail.PossibleJoiningDate,
                    JoiningOrderFilesReferences  = detail.JoiningOrderFilesReferences,
                    OriginalCreatedBy            = detail.CreatedBy,
                    OriginalCreatedDate          = detail.CreatedDate,
                    OriginalLastUpdatedBy        = detail.LastUpdatedBy,
                    OriginalLastupdate           = detail.Lastupdate,
                    ActionBy                     = actionBy,
                    ActionDate                   = actionDate
                });

                // Delete the joinee detail record
                _db.PermanentPostingJoineeDetail.Remove(detail);
                await _db.SaveChangesAsync(ct);

                result.StatusCode = 200;
                result.Description = "Joinee detail record deleted successfully.";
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
