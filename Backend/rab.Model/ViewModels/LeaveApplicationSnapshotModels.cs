#nullable disable
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using rab.Models;

namespace ViewModels;

/// <summary>
/// The 6 volatile profile attribute ids snapshotted onto a LeaveApplication so that historical
/// previews / leave cards keep showing what was true on the day of leave even after the underlying
/// employee is transferred or promoted. Only ids are stored — the EN/BN display strings are resolved
/// at render time from the existing CommonCode / MotherOrg lookup maps the frontend already loads.
/// </summary>
public class EmployeeSnapshotIds
{
    public int? RankId { get; set; }
    public int? RABUnitId { get; set; }
    public int? CorpsId { get; set; }
    public int? AppointmentId { get; set; }
    /// <summary>String to mirror vw_EmployeePersonalServiceOverview.GallantryAwardsDecorationId (which can be a CSV).</summary>
    public string DecorationId { get; set; }
    /// <summary>String to mirror vw_EmployeePersonalServiceOverview.ProfessionalQualificationId (which can be a CSV).</summary>
    public string ProfQualId { get; set; }
}

/// <summary>Wraps applicant + appliedBy + reliever — the three "static actors" set at submit time.</summary>
public class ActorsSnapshotEnvelope
{
    public EmployeeSnapshotIds Applicant { get; set; }
    public EmployeeSnapshotIds AppliedBy { get; set; }
    /// <summary>Null when no reliever is set on the application.</summary>
    public EmployeeSnapshotIds Reliever { get; set; }
}

/// <summary>One entry inside the RecommendersSnapshotJson array. Keyed by SequenceNo (always 1-based and unique within an application); EmployeeId is included for sanity-check at lookup time.</summary>
public class RecommenderSnapshotEntry : EmployeeSnapshotIds
{
    public int SequenceNo { get; set; }
    public int EmployeeId { get; set; }
}

public static class EmployeeSnapshotMapper
{
    /// <summary>Projects the live overview row to a 6-id snapshot. Returns null when the source is null (e.g. employee not found).</summary>
    public static EmployeeSnapshotIds ToSnapshot(this EmployeePersonalServiceOverview src)
    {
        if (src == null) return null;
        return new EmployeeSnapshotIds
        {
            RankId = src.ArmyRankId,
            RABUnitId = src.RABUnitId,
            CorpsId = src.CorpsId,
            AppointmentId = src.AppointmentId,
            DecorationId = src.GallantryAwardsDecorationId,
            ProfQualId = src.ProfessionalQualificationId
        };
    }
}

/// <summary>Thin System.Text.Json wrapper used by all leave-application handlers to (de)serialize snapshot JSON consistently (camelCase, ignore nulls on write).</summary>
public static class LeaveApplicationSnapshotSerializer
{
    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    public static string Serialize<T>(T value) where T : class
    {
        if (value == null) return null;
        return JsonSerializer.Serialize(value, Options);
    }

    public static T Deserialize<T>(string json) where T : class
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try { return JsonSerializer.Deserialize<T>(json, Options); }
        catch { return null; }
    }

    public static List<RecommenderSnapshotEntry> DeserializeRecommenders(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new List<RecommenderSnapshotEntry>();
        try { return JsonSerializer.Deserialize<List<RecommenderSnapshotEntry>>(json, Options) ?? new List<RecommenderSnapshotEntry>(); }
        catch { return new List<RecommenderSnapshotEntry>(); }
    }
}
