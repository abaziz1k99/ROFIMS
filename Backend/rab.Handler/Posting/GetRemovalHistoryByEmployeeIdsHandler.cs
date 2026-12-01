using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.Posting;
using rab.Model.Enums;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class GetRemovalHistoryByEmployeeIdsHandler
    : IRequestHandler<GetRemovalHistoryByEmployeeIdsRequest, List<EmployeeRemovalInfoVm>>
{
    private readonly Entity _db;

    public GetRemovalHistoryByEmployeeIdsHandler(Entity db) => _db = db;

    public async Task<List<EmployeeRemovalInfoVm>> Handle(
        GetRemovalHistoryByEmployeeIdsRequest request, CancellationToken cancellationToken)
    {
        if (request.EmployeeIds == null || request.EmployeeIds.Count == 0)
            return new List<EmployeeRemovalInfoVm>();

        var distinctIds = request.EmployeeIds.Distinct().ToList();

        // Query the view — it already resolves from/to unit names and posting order date
        var rows = await _db.VwPostingMemberRemovalInfo
            .Where(v => distinctIds.Contains(v.EmployeeId)
                     && v.PostingOrderApprovalStatusAtRemoval == ApprovalStatus.Approve)
            .ToListAsync(cancellationToken);

        // Pick latest removal per employee
        return rows
            .OrderByDescending(v => v.RemovedDate)
            .GroupBy(v => v.EmployeeId)
            .Select(g => g.First())
            .Select(v => new EmployeeRemovalInfoVm
            {
                EmployeeId = v.EmployeeId,
                DraftPostingNo = v.DraftPostingNo,
                RemovedDate = v.RemovedDate,
                PostingOrderNo = v.PostingOrderNo,
                IsInterPosting = v.IsInterPosting,
                PostingOrderDate = v.PostingOrderDate?.ToString("dd-MM-yyyy"),
                TransferToUnitName = v.TransferToUnitName,
                TransferFromUnitName = v.TransferFromUnitName,
                RemovalRemark = v.RemovalRemark,
                RemovalRemarkBN = v.RemovalRemarkBN
            })
            .ToList();
    }
}
