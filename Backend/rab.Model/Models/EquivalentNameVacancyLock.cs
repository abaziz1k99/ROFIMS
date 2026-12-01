#nullable enable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Per-office (RAB code) entry lock for the equivalent-name vacancy-distribution grid.
/// A row with IsLocked = true freezes all equivalent-name cells of that office so a user
/// cannot accidentally enter a direct distribution. Kept independent of the
/// MotherOrgRank lock so the two grids lock offices separately.
/// </summary>
[Index(nameof(OrgId), nameof(RABCodeId), IsUnique = true)]
public partial class EquivalentNameVacancyLock
{
    [Key]
    public int Id { get; set; }

    public int OrgId { get; set; }

    [JsonPropertyName("rabCodeId")]
    public int RABCodeId { get; set; }

    public bool IsLocked { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; } = "System";

    public DateTimeOffset CreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; } = "System";

    public DateTimeOffset Lastupdate { get; set; }
}
