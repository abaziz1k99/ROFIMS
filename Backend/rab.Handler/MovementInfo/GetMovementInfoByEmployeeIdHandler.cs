using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.MovementInfo;
using rab.Models;
using ViewModels;

namespace Handler.MovementInfo;

public class GetMovementInfoByEmployeeIdHandler
    : IRequestHandler<GetMovementInfoByEmployeeId, List<MovementInfoByEmployeeDto>>
{
    private readonly Entity _db;

    public GetMovementInfoByEmployeeIdHandler(Entity db) => _db = db;

    public async Task<List<MovementInfoByEmployeeDto>> Handle(
        GetMovementInfoByEmployeeId request, CancellationToken cancellationToken)
    {
        var id = request.EmployeeId;

        // Membership now resolves through the normalized MovementEmployee junction
        // (indexed seek on EmployeeId) instead of four delimiter-safe LIKE scans
        // over the JSON EmployeeIds blob.
        var rows = await (
            from m in _db.MovementInfo.AsNoTracking()
            where _db.MovementEmployee.Any(me => me.MovementId == m.MovementId && me.EmployeeId == id)
            join r in _db.CommonCode on m.MovementReasonId equals r.CodeId into rj
            from r in rj.DefaultIfEmpty()
            join mu in _db.MotherOrg on m.DestinedMotherUnitId equals mu.OrgId into muj
            from mu in muj.DefaultIfEmpty()
            join ru in _db.CommonCode on m.DestinedRABUnitId equals ru.CodeId into ruj
            from ru in ruj.DefaultIfEmpty()
            orderby m.LetterDate descending, m.MovementId descending
            select new MovementInfoByEmployeeDto
            {
                MovementId = m.MovementId,
                LetterNo = m.LetterNo,
                LetterDate = m.LetterDate,
                MovementType = m.MovementType,
                MoveOrderType = m.MoveOrderType,
                MovementReasonId = m.MovementReasonId,
                MovementReason = r != null ? r.CodeValueEN : null,
                MovementReasonBN = r != null ? r.CodeValueBN : null,
                DestinedMotherUnitId = m.DestinedMotherUnitId,
                DestinedMotherUnit = mu != null ? mu.OrgNameEN : null,
                DestinedMotherUnitBN = mu != null ? mu.OrgNameBN : null,
                DestinedRABUnitId = m.DestinedRABUnitId,
                DestinedRABUnit = ru != null ? ru.CodeValueEN : null,
                DestinedRABUnitBN = ru != null ? ru.CodeValueBN : null,
                DateOfRelease = m.DateOfRelease,
                DateOfReduce = m.DateOfReduce,
                HandoverDate = m.HandoverDate,
                TakeoverDate = m.TakeoverDate,
                IsReturned = m.IsReturned,
                ReturnDate = m.ReturnDate
            }).ToListAsync(cancellationToken);

        return rows;
    }
}
