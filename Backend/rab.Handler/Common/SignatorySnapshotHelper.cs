#nullable disable
using System.Text.Json;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.Common;

/// <summary>
/// Builds a <see cref="SignatorySnapshot"/> for a signatory at sign time by reusing
/// <see cref="GetEmployeeBriefProfile"/> — the same query the live signature block
/// uses — so a frozen snapshot equals exactly what the live block would have shown
/// (Prefix / MotherOrgRank / AppointmentCategory). Returns <c>null</c> when the
/// employee cannot be resolved, leaving the column NULL so consumers fall back to live.
/// </summary>
public static class SignatorySnapshotHelper
{
    public static async Task<SignatorySnapshot> BuildAsync(IMediator mediator, int employeeId, DateTimeOffset at, CancellationToken ct = default)
    {
        if (employeeId <= 0) return null;

        var p = await mediator.Send(new GetEmployeeBriefProfile(employeeId), ct);
        if (p == null) return null;

        return new SignatorySnapshot
        {
            EmployeeId    = p.EmployeeID,
            RabId         = p.RabId,
            PrefixEN      = p.PrefixEN,
            PrefixBN      = p.PrefixBN,
            NameEN        = p.NameEN,
            NameBN        = p.NameBN,
            RankEN        = p.RankEN,
            RankBN        = p.RankBN,
            AppointmentEN = p.AppointmentEN,
            AppointmentBN = p.AppointmentBN,
            SnapshotAtUtc = at
        };
    }

    /// <summary>Convenience: build and serialize to the JSON string stored on a note-sheet column.</summary>
    public static async Task<string> BuildJsonAsync(IMediator mediator, int employeeId, DateTimeOffset at, CancellationToken ct = default)
    {
        var snap = await BuildAsync(mediator, employeeId, at, ct);
        return snap == null ? null : JsonSerializer.Serialize(snap);
    }
}
