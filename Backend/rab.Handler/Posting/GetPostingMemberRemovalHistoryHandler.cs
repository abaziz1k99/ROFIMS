using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.Posting;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class GetPostingMemberRemovalHistoryHandler : IRequestHandler<GetPostingMemberRemovalHistoryRequest, List<PostingMemberRemovalHistoryVm>>
{
    private readonly Entity _db;

    public GetPostingMemberRemovalHistoryHandler(Entity db) => _db = db;

    public async Task<List<PostingMemberRemovalHistoryVm>> Handle(GetPostingMemberRemovalHistoryRequest request, CancellationToken cancellationToken)
    {
        var histories = await _db.PostingMemberRemovalHistory
            .Where(h => h.DraftPostingMasterId == request.DraftPostingMasterId
                        && h.IsInterPosting == request.IsInterPosting)
            .OrderByDescending(h => h.CreatedDate)
            .ToListAsync(cancellationToken);

        if (histories.Count == 0)
            return new List<PostingMemberRemovalHistoryVm>();

        // Batch-load employee display fields
        var empIds = histories.Select(h => h.EmployeeId).Distinct().ToList();
        var empMap = await _db.EmployeeInfo
            .Where(e => empIds.Contains(e.EmployeeID))
            .Select(e => new { e.EmployeeID, e.ServiceId, e.RABID, e.FullNameEN })
            .ToDictionaryAsync(e => e.EmployeeID, cancellationToken);

        return histories.Select(h =>
        {
            empMap.TryGetValue(h.EmployeeId, out var emp);
            return new PostingMemberRemovalHistoryVm
            {
                Id                          = h.Id,
                DraftPostingMasterId        = h.DraftPostingMasterId,
                IsInterPosting              = h.IsInterPosting,
                DraftPostingNo              = h.DraftPostingNo,
                EmployeeId                  = h.EmployeeId,
                ServiceId                   = emp?.ServiceId,
                RabId                       = emp?.RABID,
                FullNameEN                  = emp?.FullNameEN,
                OriginalTransferRabUnitId   = h.OriginalTransferRabUnitId,
                OriginalTransferRabUnitName = h.OriginalTransferRabUnitName,
                OriginalTransferWingName    = h.OriginalTransferWingName,
                OriginalTransferBranchName  = h.OriginalTransferBranchName,
                OriginalTransferSectionName = h.OriginalTransferSectionName,
                OriginalRemarks             = h.OriginalRemarks,
                NoteSheetId                 = h.NoteSheetId,
                NoteSheetNo                 = h.NoteSheetNo,
                NoteSheetStatusAtRemoval    = h.NoteSheetStatusAtRemoval,
                CreatedBy                   = h.CreatedBy,
                CreatedDate                 = h.CreatedDate
            };
        }).ToList();
    }
}
