using System;
using System.Threading;

namespace rab.Models
{
    /// <summary>
    /// Scoped (async-flow-local) switch to suppress CRUD audit logging for the current
    /// execution path. Use this around bulk / ETL / import code so a batch of N records
    /// does NOT write N audit rows inside one giant transaction (the main performance killer).
    ///
    /// Usage:
    /// <code>
    /// using (AuditSuppressor.Suppress())
    /// {
    ///     // bulk inserts/updates here -> no audit rows written
    ///     await db.SaveChangesAsync();
    /// }
    /// </code>
    ///
    /// Backed by <see cref="AsyncLocal{T}"/> so suppression flows with the logical call
    /// context (including awaits) and never leaks across requests/threads.
    /// </summary>
    public static class AuditSuppressor
    {
        private static readonly AsyncLocal<bool> _suppressed = new AsyncLocal<bool>();

        /// <summary>True when audit logging is currently suppressed for this async flow.</summary>
        public static bool IsSuppressed => _suppressed.Value;

        /// <summary>
        /// Suppresses auditing until the returned token is disposed. Re-entrant safe:
        /// disposal restores the previous state, so nested scopes behave correctly.
        /// </summary>
        public static IDisposable Suppress()
        {
            var previous = _suppressed.Value;
            _suppressed.Value = true;
            return new Restore(previous);
        }

        private sealed class Restore : IDisposable
        {
            private readonly bool _previous;
            private bool _disposed;

            public Restore(bool previous) => _previous = previous;

            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                _suppressed.Value = _previous;
            }
        }
    }
}
