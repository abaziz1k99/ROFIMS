using System.Threading.Tasks;

namespace Interfaces
{
    /// <summary>
    /// Sends an in-app notification (persisted UserNotification + real-time SignalR) to the
    /// note-sheet's current pending approver. Best-effort — callers wrap in try/catch so a
    /// notification failure never breaks the note-sheet save/approve transaction.
    /// </summary>
    public interface INoteSheetApprovalNotifier
    {
        Task NotifyCurrentApproverAsync(rab.Models.NoteSheetInfo entity);
    }
}
