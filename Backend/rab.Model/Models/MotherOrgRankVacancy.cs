#nullable enable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

[Index(nameof(OrgId), nameof(MotherOrgRankId), IsUnique = true)]
public partial class MotherOrgRankVacancy
{
    [Key]
    public int Id { get; set; }

    public int OrgId { get; set; }

    public int MotherOrgRankId { get; set; }

    public int TotalVacancy { get; set; }

    public bool Status { get; set; } = true;

    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; } = "System";

    public DateTimeOffset CreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; } = "System";

    public DateTimeOffset Lastupdate { get; set; }
}
