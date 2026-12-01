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

public class GetDraftInterPostingByIdHandler : IRequestHandler<GetDraftInterPostingByIdRequest, DraftInterPostingMasterWithDetailsDto>
{
    private readonly Entity _db;

    public GetDraftInterPostingByIdHandler(Entity db) => _db = db;

    public async Task<DraftInterPostingMasterWithDetailsDto> Handle(GetDraftInterPostingByIdRequest request, CancellationToken cancellationToken)
    {
        var master = await _db.DraftInterPostingMaster.AsNoTracking().FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);
        if (master == null) return null;

        var details = await _db.DraftInterPostingDetail.AsNoTracking()
            .Where(d => d.DraftInterPostingMasterId == request.Id)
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
            : new Dictionary<int, string>();

        var typeMap = await EmployeeTypeNamesHelper.BuildMapAsync(_db, new[] { master.EmployeeTypeIds }, cancellationToken);
        var (typeEn, typeBn) = EmployeeTypeNamesHelper.ResolveNames(master.EmployeeTypeIds, typeMap);

        return new DraftInterPostingMasterWithDetailsDto
        {
            Id = master.Id,
            DraftInterPostingNo = master.DraftInterPostingNo,
            DraftInterPostingDate = master.DraftInterPostingDate.ToString("yyyy-MM-dd"),
            DraftInterPostingStatus = master.DraftInterPostingStatus,
            CreatedBy = master.CreatedBy,
            CreatedDate = master.CreatedDate,
            EmployeeTypeIds = master.EmployeeTypeIds,
            EmployeeTypeNames = typeEn,
            EmployeeTypeNamesBN = typeBn,
            Details = details.Select(d =>
            {
                empMap.TryGetValue(d.EmployeeId, out var emp);
                return new DraftInterPostingDetailDto
                {
                    Id = d.Id,
                    EmployeeId = d.EmployeeId,
                    MemberTypeId = emp?.MemberTypeId,
                    TransferRabUnitId = d.TransferRabUnitId,
                    TransferRabUnitName = d.TransferRabUnitId.HasValue && unitMap.TryGetValue(d.TransferRabUnitId.Value, out var uName) ? uName : null,
                    Remarks = d.Remarks,
                    InterPostingRemark = d.InterPostingRemark,
                    InterPostingRemarkType = d.InterPostingRemarkType,
                    ServiceId = emp?.ServiceId,
                    Rank = emp?.RankName,
                    Corps = emp?.CorpsName,
                    Trade = emp?.TradeName,
                    Name = emp?.FullNameEN,
                    MotherUnit = emp?.MotherUnitName,
                    RabUnit = emp?.MotherUnitName,
                    RabJoingdate = emp?.JoiningDateInRAB?.ToString("yyyy-MM-dd")
                };
            }).ToList()
        };
    }
}
