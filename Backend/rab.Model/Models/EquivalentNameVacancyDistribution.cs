#nullable enable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

[Index(nameof(OrgId), nameof(EquivalentNameId), nameof(RABCodeId), IsUnique = true)]
public partial class EquivalentNameVacancyDistribution
{
    [Key]
    public int Id { get; set; }

    public int OrgId { get; set; }

    public int EquivalentNameId { get; set; }

    [JsonPropertyName("rabCodeId")]
    public int RABCodeId { get; set; }

    public int Quantity { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; } = "System";

    public DateTimeOffset CreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; } = "System";

    public DateTimeOffset Lastupdate { get; set; }
}
