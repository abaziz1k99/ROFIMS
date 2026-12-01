using System.Threading.Tasks;

namespace Interfaces
{
    /// <summary>Persists user notifications to the database so they survive reload and are available after login.</summary>
    public interface INotificationPersistService
    {
        /// <summary>Persists a notification and returns its database Id.</summary>
        Task<long> PersistAsync(string recipientUserId, string type, string title, string message, string link = null, object data = null, int? sourceId = null);
    }
}
