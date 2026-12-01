using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.Posting;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class GetDraftNewPostingByIdHandler : IRequestHandler<GetDraftNewPostingByIdRequest, DraftPostingMasterWithDetailsDto>
{
    private readonly Entity _db;

    public GetDraftNewPostingByIdHandler(Entity db) => _db = db;

    public async Task<DraftPostingMasterWithDetailsDto> Handle(GetDraftNewPostingByIdRequest request, CancellationToken cancellationToken)
    {
        var master = await _db.DraftPostingMaster.AsNoTracking().FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);
        if (master == null) return null;

        var details = await _db.DraftPostingDetail.AsNoTracking()
            .Where(d => d.DraftPostingMasterId == request.Id)
            .OrderBy(d => d.Id)
            .ToListAsync(cancellationToken);

        var employeeIds = details.Select(d => d.EmployeeId).Distinct().ToList();
        var employees = await _db.VwEmployeeList.AsNoTracking()
            .Where(v => employeeIds.Contains(v.EmployeeID))
            .ToListAsync(cancellationToken);
        var empMap = employees.ToDictionary(e => e.EmployeeID);

        // Resolve TransferRabUnit names from CommonCode
        var unitIds = details.Where(d => d.TransferRabUnitId.HasValue).Select(d => d.TransferRabUnitId.Value).Distinct().ToList();
        var unitMap = unitIds.Count > 0
            ? await _db.CommonCode.AsNoTracking().Where(c => unitIds.Contains(c.CodeId)).ToDictionaryAsync(c => c.CodeId, c => c.CodeValueEN ?? c.DisplayCodeValueEN ?? "", cancellationToken)
            : new System.Collections.Generic.Dictionary<int, string>();

        var typeMap = await EmployeeTypeNamesHelper.BuildMapAsync(_db, new[] { master.EmployeeTypeIds }, cancellationToken);
        var (typeEn, typeBn) = EmployeeTypeNamesHelper.ResolveNames(master.EmployeeTypeIds, typeMap);

        return new DraftPostingMasterWithDetailsDto
        {
            Id = master.Id,
            DraftPostingNo = master.DraftPostingNo,
            DraftPostingDate = master.DraftPostingDate.ToString("yyyy-MM-dd"),
            DraftPostingStatus = master.DraftPostingStatus,
            CreatedBy = master.CreatedBy,
            CreatedDate = master.CreatedDate,
            EmployeeTypeIds = master.EmployeeTypeIds,
            EmployeeTypeNames = typeEn,
            EmployeeTypeNamesBN = typeBn,
            Details = details.Select(d =>
            {
                empMap.TryGetValue(d.EmployeeId, out var emp);
                return new DraftPostingDetailDto
                {
                    Id = d.Id,
                    EmployeeId = d.EmployeeId,
                    MemberTypeId = emp?.MemberTypeId,
                    TransferRabUnitId = d.TransferRabUnitId,
                    TransferRabUnitName = d.TransferRabUnitId.HasValue && unitMap.TryGetValue(d.TransferRabUnitId.Value, out var uName) ? uName : null,
                    Remarks = d.Remarks,
                    SendingRemark = d.SendingRemark,
                    SendingRemarkType = d.SendingRemarkType,
                    ServiceId = emp?.ServiceId,
                    Rank = emp?.RankName,
                    Corps = emp?.CorpsName,
                    Trade = emp?.TradeName,
                    Name = emp?.FullNameEN,
                    MotherUnit = emp?.MotherUnitName,
                    RabJoingdate = emp?.JoiningDateInRAB?.ToString("yyyy-MM-dd")
                };
            }).ToList()
        };
    }
}
