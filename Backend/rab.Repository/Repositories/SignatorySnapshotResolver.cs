#nullable disable
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

/// <summary>
/// Freezes an approver's identity (name / rank / appointment, EN+BN) for
/// office-order / clearance signature blocks, so an approved document never drifts
/// when the person is later promoted or reassigned.
///
/// Resolution is IDENTICAL to GetEmployeeBriefProfile (Prefix / MotherOrgRank /
/// AppointmentCategory) — the same source the live detail views use — so a frozen
/// snapshot equals exactly what the view would have shown at sign time. This
/// repository-layer mirror exists because repository services cannot reference the
/// handler layer's SignatorySnapshotHelper.
/// </summary>
public static class SignatorySnapshotResolver
{
    public static async Task<string> ResolveJsonAsync(Entity db, int? employeeId, DateTimeOffset at, CancellationToken ct = default)
    {
        if (!employeeId.HasValue || employeeId.Value <= 0) return null;

        if (db.OrganizationScopeRestricted && !await db.EmployeeInfo.AnyAsync(e => e.EmployeeID == employeeId.Value, ct))
            throw new OrganizationScopeViolationException();

        var p = await db.Database
            .SqlQuery<EmployeeBriefProfile>($"""
                SELECT
                    e.[EmployeeID],
                    e.[RABID]                   AS RabId,
                    e.[FullNameEN]              AS NameEN,
                    e.[FullNameBN]              AS NameBN,
                    cc_prefix.[CodeValueEN]     AS PrefixEN,
                    cc_prefix.[CodeValueBN]     AS PrefixBN,
                    cc_rank.[CodeValueEN]       AS RankEN,
                    cc_rank.[CodeValueBN]       AS RankBN,
                    cc_appt.[CodeValueEN]       AS AppointmentEN,
                    cc_appt.[CodeValueBN]       AS AppointmentBN,
                    CAST(NULL AS NVARCHAR(20))  AS MobileNo,
                    CAST(NULL AS NVARCHAR(20))  AS MobileNoOfficial,
                    CAST(NULL AS NVARCHAR(200)) AS MotherOrgEN,
                    CAST(NULL AS NVARCHAR(200)) AS MotherOrgBN
                FROM [dbo].[EmployeeInfo] e
                LEFT JOIN [dbo].[CommonCode] cc_prefix
                    ON cc_prefix.[CodeId] = e.[Prefix]       AND cc_prefix.[CodeType] = N'Prefix'
                LEFT JOIN [dbo].[CommonCode] cc_rank
                    ON cc_rank.[CodeId]   = e.[Rank]         AND cc_rank.[CodeType]   = N'MotherOrgRank'
                LEFT JOIN [dbo].[CommonCode] cc_appt
                    ON cc_appt.[CodeId]   = e.[Appointment]  AND cc_appt.[CodeType]   = N'AppointmentCategory'
                WHERE e.[EmployeeID] = {employeeId.Value}
            """)
            .FirstOrDefaultAsync(ct);

        if (p == null) return null;

        var snap = new SignatorySnapshot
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
        return JsonSerializer.Serialize(snap);
    }
}
