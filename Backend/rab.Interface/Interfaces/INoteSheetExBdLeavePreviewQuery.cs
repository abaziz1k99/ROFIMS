using rab.Models;

namespace Interfaces;

public interface INoteSheetExBdLeavePreviewQuery
{
    Task<NoteSheetExBdLeavePreview> GetByNoteSheetIdAsync(int noteSheetId, CancellationToken cancellationToken = default);
}
