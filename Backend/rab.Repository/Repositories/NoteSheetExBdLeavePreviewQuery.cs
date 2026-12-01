using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class NoteSheetExBdLeavePreviewQuery : INoteSheetExBdLeavePreviewQuery
{
    private readonly Entity _db;

    public NoteSheetExBdLeavePreviewQuery(Entity db)
    {
        _db = db;
    }

    public async Task<NoteSheetExBdLeavePreview> GetByNoteSheetIdAsync(int noteSheetId, CancellationToken cancellationToken = default)
    {
        return await _db.VwNoteSheetExBdLeavePreview
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.NoteSheetId == noteSheetId, cancellationToken);
    }
}
