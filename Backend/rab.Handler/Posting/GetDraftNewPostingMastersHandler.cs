using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.Posting;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class GetDraftNewPostingMastersHandler : IRequestHandler<GetDraftNewPostingMastersRequest, List<DraftPostingMasterDto>>
{
    private readonly Entity _db;

    public GetDraftNewPostingMastersHandler(Entity db)
    {
        _db = db;
    }

    public async Task<List<DraftPostingMasterDto>> Handle(GetDraftNewPostingMastersRequest request, CancellationToken cancellationToken)
    {
        var masters = await _db.DraftPostingMaster
            .AsNoTracking()
            .OrderByDescending(m => m.CreatedDate)
            .ToListAsync(cancellationToken);

        var ids = masters.Select(m => m.Id).ToList();
        var counts = await _db.DraftPostingDetail
            .AsNoTracking()
            .Where(d => ids.Contains(d.DraftPostingMasterId))
            .GroupBy(d => d.DraftPostingMasterId)
            .Select(g => new { MasterId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var countMap = counts.ToDictionary(x => x.MasterId, x => x.Count);

        // Find which DraftPostingMaster ids already have a NoteSheetInfo linked
        var usedMasterIds = await _db.NoteSheetInfo
            .AsNoTracking()
            .Where(ns => ns.DraftPostingMasterId.HasValue && ids.Contains(ns.DraftPostingMasterId.Value))
            .Select(ns => ns.DraftPostingMasterId.Value)
            .Distinct()
            .ToListAsync(cancellationToken);
        var usedSet = new System.Collections.Generic.HashSet<int>(usedMasterIds);

        var typeMap = await EmployeeTypeNamesHelper.BuildMapAsync(_db, masters.Select(m => m.EmployeeTypeIds), cancellationToken);

        return masters.Select(m =>
        {
            var (typeEn, typeBn) = EmployeeTypeNamesHelper.ResolveNames(m.EmployeeTypeIds, typeMap);
            return new DraftPostingMasterDto
            {
                Id = m.Id,
                DraftPostingNo = m.DraftPostingNo,
                DraftPostingDate = m.DraftPostingDate.ToString("yyyy-MM-dd"),
                DraftPostingStatus = m.DraftPostingStatus,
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
