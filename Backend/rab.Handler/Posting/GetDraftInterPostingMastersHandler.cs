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

public class GetDraftInterPostingMastersHandler : IRequestHandler<GetDraftInterPostingMastersRequest, List<DraftInterPostingMasterDto>>
{
    private readonly Entity _db;

    public GetDraftInterPostingMastersHandler(Entity db)
    {
        _db = db;
    }

    public async Task<List<DraftInterPostingMasterDto>> Handle(GetDraftInterPostingMastersRequest request, CancellationToken cancellationToken)
    {
        var masters = await _db.DraftInterPostingMaster
            .AsNoTracking()
            .OrderByDescending(m => m.CreatedDate)
            .ToListAsync(cancellationToken);

        var ids = masters.Select(m => m.Id).ToList();
        var counts = await _db.DraftInterPostingDetail
            .AsNoTracking()
            .Where(d => ids.Contains(d.DraftInterPostingMasterId))
            .GroupBy(d => d.DraftInterPostingMasterId)
            .Select(g => new { MasterId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var countMap = counts.ToDictionary(x => x.MasterId, x => x.Count);

        // Find which DraftInterPostingMaster ids already have a NoteSheetInfo linked
        var usedMasterIds = await _db.NoteSheetInfo
            .AsNoTracking()
            .Where(ns => ns.DraftPostingMasterId.HasValue && ids.Contains(ns.DraftPostingMasterId.Value)
                && ns.NoteSheetType == NoteSheetType.InterPosting)
            .Select(ns => ns.DraftPostingMasterId.Value)
            .Distinct()
            .ToListAsync(cancellationToken);
        var usedSet = new System.Collections.Generic.HashSet<int>(usedMasterIds);

        var typeMap = await EmployeeTypeNamesHelper.BuildMapAsync(_db, masters.Select(m => m.EmployeeTypeIds), cancellationToken);

        return masters.Select(m =>
        {
            var (typeEn, typeBn) = EmployeeTypeNamesHelper.ResolveNames(m.EmployeeTypeIds, typeMap);
            return new DraftInterPostingMasterDto
            {
                Id = m.Id,
                DraftInterPostingNo = m.DraftInterPostingNo,
                DraftInterPostingDate = m.DraftInterPostingDate.ToString("yyyy-MM-dd"),
                DraftInterPostingStatus = m.DraftInterPostingStatus,
                CreatedBy = m.CreatedBy,
                CreatedDate = m.CreatedDate,
                DetailCount = countMap.TryGetValue(m.Id, out var c) ? c : 0,
                HasNoteSheet = usedSet.Contains(m.Id),
                EmployeeTypeIds = m.EmployeeTypeIds,
                EmployeeTypeNames = typeEn,
                EmployeeTypeNamesBN = typeBn
            };
        }).ToList();
    }
}
