#nullable enable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

public partial class RoleMenuPermission
{
    [Key]
    public long Id { get; set; }

    [Required]
    [StringLength(450)]
    public string RoleId { get; set; } = null!;

    public int MenuId { get; set; }

    public bool CanView { get; set; }

    public bool CanSpecialView { get; set; }

    public bool CanInsert { get; set; }

    public bool CanUpdate { get; set; }

    public bool CanDelete { get; set; }

    public bool IsActive { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; } = null!;

    public DateTimeOffset CreatedDate { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; } = null!;

    public DateTimeOffset LastUpdatedDate { get; set; }

    [JsonIgnore]
    [ForeignKey(nameof(MenuId))]
    public virtual Menu? Menu { get; set; }
}
