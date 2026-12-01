using System.Collections.Concurrent;

namespace Identity.Services;

/// <summary>Disconnects existing local hub connections when an administrator changes a binding.</summary>
public sealed class UserIpConnections
{
    private sealed record Connection(string UserId, string ClientIp, Action Abort);
    private readonly ConcurrentDictionary<string, Connection> connections = new();

    public void Add(string connectionId, string userId, string clientIp, Action abort) =>
        connections[connectionId] = new(userId, clientIp, abort);

    public void Remove(string connectionId) => connections.TryRemove(connectionId, out _);
    public void DisconnectUser(string userId)
    {
        foreach (var (id, connection) in connections)
            if (connection.UserId == userId && connections.TryRemove(id, out _)) connection.Abort();
    }

    public void DisconnectDisallowed(string userId, string binding)
    {
        foreach (var (id, connection) in connections)
        {
            if (connection.UserId == userId && !UserIpBinding.IsAllowed(binding, connection.ClientIp)
                && connections.TryRemove(id, out _))
                connection.Abort();
        }
    }
}
