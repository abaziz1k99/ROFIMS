using rab.Models;

namespace Interfaces;

public interface IExBdLeaveNoteSheetBodyDataQuery
{
    Task<ExBdLeaveNoteSheetBodyData> GetByApplicationIdAsync(int exBdLeaveApplicationId, CancellationToken cancellationToken = default);
}
