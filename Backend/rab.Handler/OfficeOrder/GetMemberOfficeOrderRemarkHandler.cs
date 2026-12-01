using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.OfficeOrder;
using rab.Models;
using ViewModels;

namespace Handler.OfficeOrder;

/// <summary>
/// Reads the member's OfficeOrderRemark and RTURemark from vw_MemberAllRemarks — the same text the
/// member-type report's Remarks column shows, so the two never disagree.
/// </summary>
public class GetMemberOfficeOrderRemarkHandler : IRequestHandler<GetMemberOfficeOrderRemarkRequest, MemberOfficeOrderRemarkDto>
{
    private readonly Entity _db;

    public GetMemberOfficeOrderRemarkHandler(Entity db) => _db = db;

    public async Task<MemberOfficeOrderRemarkDto> Handle(GetMemberOfficeOrderRemarkRequest request, CancellationToken cancellationToken)
    {
        return await _db.VwMemberAllRemarks
            .AsNoTracking()
            .Where(r => r.EmployeeId == request.EmployeeId)
            .Select(r => new MemberOfficeOrderRemarkDto
            {
                Remark = r.OfficeOrderRemark,
                RemarkBN = r.OfficeOrderRemarkBN,
                RtuRemark = r.RTURemark,
                RtuRemarkBN = r.RTURemarkBN
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? new MemberOfficeOrderRemarkDto();
    }
}
