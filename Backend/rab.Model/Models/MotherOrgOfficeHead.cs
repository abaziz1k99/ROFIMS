#nullable disable
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Office head assigned to a Mother Organization. One head presides over many
/// of that mother org's units (see <see cref="Units"/>).
/// </summary>
public partial class MotherOrgOfficeHead
{
    [Key]
    public int OrgHeadId { get; set; }

    /// <summary>The parent Mother Organization (a MotherOrg row with ParentOrg = null).</summary>
    public int MotherOrgId { get; set; }

    [Required]
    [StringLength(200)]
    [Unicode(false)]
    public string HeadNameEN { get; set; }

    [StringLength(255)]
    public string HeadNameBN { get; set; }

    public bool Status { get; set; } = true;

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; } = null!;

    public DateTimeOffset CreatedDate { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; } = null!;

    public DateTimeOffset Lastupdate { get; set; }

    public virtual ICollection<MotherOrgOfficeHeadUnit> Units { get; set; } = new List<MotherOrgOfficeHeadUnit>();
}
