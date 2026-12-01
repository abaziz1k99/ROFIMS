#nullable enable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Per-office (RAB code) entry lock for the vacancy-distribution-summary grid.
/// A row with IsLocked = true freezes all rank cells of that office so a user
/// cannot accidentally enter a direct distribution. Keyed per Mother Org.
/// </summary>
[Index(nameof(OrgId), nameof(RABCodeId), IsUnique = true)]
public partial class MotherOrgVacancyLock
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
