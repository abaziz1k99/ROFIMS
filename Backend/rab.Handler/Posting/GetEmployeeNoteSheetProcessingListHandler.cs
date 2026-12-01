using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Queries.Posting;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class GetEmployeeNoteSheetProcessingListHandler
    : IRequestHandler<GetEmployeeNoteSheetProcessingListRequest, List<EmployeeNoteSheetProcessingDto>>
{
    private readonly Entity _db;

    public GetEmployeeNoteSheetProcessingListHandler(Entity db) => _db = db;

    public async Task<List<EmployeeNoteSheetProcessingDto>> Handle(
        GetEmployeeNoteSheetProcessingListRequest request, CancellationToken cancellationToken)
    {
        if (_db.OrganizationScopeRestricted && !await _db.EmployeeInfo.AnyAsync(e => e.EmployeeID == request.EmployeeId, cancellationToken)) return new();
        var p = new SqlParameter("@EmployeeId", request.EmployeeId);
        var rows = await _db.Database
            .SqlQueryRaw<EmployeeNoteSheetProcessingDto>(
                "EXEC dbo.usp_GetEmployeeNoteSheetProcessingList @EmployeeId", p)
            .ToListAsync(cancellationToken);
        if (!_db.OrganizationScopeRestricted) return rows;
        var ids = rows.Where(r => r.NoteSheetId.HasValue).Select(r => r.NoteSheetId.Value).Distinct().ToArray();
        var visible = await _db.NoteSheetInfo.Where(n => ids.Contains(n.NoteSheetId)).Select(n => n.NoteSheetId).ToListAsync(cancellationToken);
        return rows.Where(r => r.NoteSheetId.HasValue && visible.Contains(r.NoteSheetId.Value)).ToList();
    }
}
