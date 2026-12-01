#nullable enable
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

public partial class Menu
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string MenuNameEn { get; set; } = null!;

    [StringLength(200)]
    public string? MenuNameBangla { get; set; }

    public int? ParentMenuId { get; set; }

    [StringLength(100)]
    public string? IconName { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? IconType { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CssClass { get; set; }

    public byte MenuType { get; set; }

    [StringLength(300)]
    public string? RouterName { get; set; }

    public bool ExactMatch { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RouterOutlet { get; set; }

    public bool IsExternal { get; set; }

    [StringLength(1000)]
    public string? Url { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Target { get; set; }

    public string? RouteParamsJson { get; set; }

    public int SortOrder { get; set; }

    public bool IsVisible { get; set; }

    public bool IsActive { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? PermissionKey { get; set; }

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

    [JsonIgnore]
    [ForeignKey(nameof(ParentMenuId))]
    public virtual Menu? ParentMenu { get; set; }

    [JsonIgnore]
    [InverseProperty(nameof(ParentMenu))]
    public virtual ICollection<Menu> Children { get; set; } = new List<Menu>();
}
