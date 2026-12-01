using System.Threading.Tasks;

namespace Interfaces
{
    /// <summary>
    /// Notifies every user whose org-tree access scope covers a movement's destined
    /// RAB unit that a movement order has been generated (persisted UserNotification
    /// + real-time SignalR). Best-effort — callers wrap in try/catch so a
    /// notification failure never breaks the movement save.
    /// </summary>
    public interface IMovementGeneratedNotifier
    {
        Task NotifyScopeUsersAsync(rab.Models.MovementInfo movement);
    }
}
