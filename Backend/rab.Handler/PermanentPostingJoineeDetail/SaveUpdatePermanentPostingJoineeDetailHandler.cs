using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Interfaces;
using Commands.PermanentPostingJoineeDetail;
using rab.Models;
using ViewModels;

namespace Handler.PermanentPostingJoineeDetail
{
    public class SaveUpdatePermanentPostingJoineeDetailHandler : IRequestHandler<SaveUpdatePermanentPostingJoineeDetail, ResultViewModel>
    {
        private readonly IPermanentPostingJoineeDetail _repo;
        private readonly Entity _db;
        private readonly IHttpContextAccessor _httpContext;

        public SaveUpdatePermanentPostingJoineeDetailHandler(
            IPermanentPostingJoineeDetail repo,
            Entity db,
            IHttpContextAccessor httpContext)
        {
            _repo = repo;
            _db = db;
            _httpContext = httpContext;
        }

        public async Task<ResultViewModel> Handle(SaveUpdatePermanentPostingJoineeDetail request, CancellationToken ct)
        {
            try
            {
                var model = request.Model;

                // ── One new-posting record per member ─────────────────────────────
                // The same person must not appear twice in the New Posting Person list.
                // Identity is EmployeeId when the joinee is linked to a real member,
                // otherwise the (ServiceId + PrefixId + MotherOrgId) triple — ServiceId
                // alone is NOT unique across mother orgs (NO-4567 Army vs O-4567 Navy).
                // Both keys are tested every time, not one or the other: the user may
                // have typed the Service ID without pressing Search (so this row has no
                // EmployeeId) while the row already on file was created via Search (so
                // it has one) — or the other way round. Checking only the key this row
                // happens to carry would let that pair through as two records.
                var modelId      = model.Id;
                var empId        = model.EmployeeId;
                var serviceId    = model.ServiceId;
                var prefixId     = model.PrefixId;
                var motherOrgId  = model.MotherOrgId;
                var hasServiceKey = !string.IsNullOrWhiteSpace(serviceId);

                var duplicateExists = (empId.HasValue || hasServiceKey)
                    && await _db.PermanentPostingJoineeDetail
                        .AsNoTracking()
                        .AnyAsync(x => x.Id != modelId
                                    && ((empId != null && x.EmployeeId == empId)
                                        || (hasServiceKey
                                            && x.ServiceId == serviceId
                                            && x.PrefixId == prefixId
                                            && x.MotherOrgId == motherOrgId)), ct);

                if (duplicateExists)
                {
                    return new ResultViewModel
                    {
                        StatusCode = 409,
                        Description = "This member already has a New Posting Person record. A member cannot have two."
                    };
                }

                // ── Derived entry status ──────────────────────────────────────────
                // A joinee who is already in EmployeeInfo as a non-ex-member needs no
                // new-joinee data entry — their record exists, so the entry IS complete
                // and they must not sit in the pending list.
                //
                // Promote-only: never force the flag back to false. emp-basic-info sets
                // it to true right after creating the employee, on a detail row whose
                // EmployeeId is still null; demoting would undo that completion.
                if (!model.IsAddedInNewJoineeDataEntry)
                {
                    var existingMemberStatus = model.EmployeeId.HasValue
                        ? await _db.EmployeeInfo.AsNoTracking()
                            .Where(e => e.EmployeeID == model.EmployeeId.Value)
                            .Select(e => e.PostingStatus)
                            .FirstOrDefaultAsync(ct)
                        : (!string.IsNullOrWhiteSpace(model.ServiceId)
                            ? await _db.EmployeeInfo.AsNoTracking()
                                .Where(e => e.ServiceId == model.ServiceId
                                         && e.Prefix == model.PrefixId
                                         && e.OrgId == model.MotherOrgId)
                                .Select(e => e.PostingStatus)
                                .FirstOrDefaultAsync(ct)
                            : null);

                    if (existingMemberStatus != null && existingMemberStatus != PostingStatus.ExMember)
                        model.IsAddedInNewJoineeDataEntry = true;
                }

                // If updating (Id > 0), log the current state BEFORE overwrite
                if (request.Model.Id > 0)
                {
                    var existing = await _db.PermanentPostingJoineeDetail
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == request.Model.Id, ct);

                    if (existing != null)
                    {
                        var actionBy = _httpContext.HttpContext?.User?.Identity?.Name ?? "system";

                        _db.PermanentPostingJoineeDetailLog.Add(new PermanentPostingJoineeDetailLog
                        {
                            OriginalDetailId             = existing.Id,
                            Action                       = "Update",
                            PermanentPostingMORecordId   = existing.PermanentPostingMORecordId,
                            IsAddedInNewJoineeDataEntry  = existing.IsAddedInNewJoineeDataEntry,
                            EmployeeId                   = existing.EmployeeId,
                            PrefixId                     = existing.PrefixId,
                            MotherOrgId                  = existing.MotherOrgId,
                            MotherOrgUnitId              = existing.MotherOrgUnitId,
                            MemberType                   = existing.MemberType,
                            Rank                         = existing.Rank,
                            Corps                        = existing.Corps,
                            Trade                        = existing.Trade,
                            ServiceId                    = existing.ServiceId,
                            PreviousRabId                = existing.PreviousRabId,
                            NameBangla                   = existing.NameBangla,
                            JoiningOrderNo               = existing.JoiningOrderNo,
                            JoiningOrderDate             = existing.JoiningOrderDate,
                            PossibleJoiningDate          = existing.PossibleJoiningDate,
                            JoiningOrderFilesReferences  = existing.JoiningOrderFilesReferences,
                            OriginalCreatedBy            = existing.CreatedBy,
                            OriginalCreatedDate          = existing.CreatedDate,
                            OriginalLastUpdatedBy        = existing.LastUpdatedBy,
                            OriginalLastupdate           = existing.Lastupdate,
                            ActionBy                     = actionBy,
                            ActionDate                   = DateTimeOffset.UtcNow
                        });

                        await _db.SaveChangesAsync(ct);
                    }
                }

                // Proceed with the actual save/update via repository
                return await _repo.SaveUpdateAsync(request.expression, request.Model);
            }
            catch (Exception) { throw; }
        }
    }
}
