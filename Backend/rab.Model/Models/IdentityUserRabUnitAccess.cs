#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("IdentityUserRabUnitAccess")]
public partial class IdentityUserRabUnitAccess
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(450)]
    public string IdentityUserId { get; set; }

    [Required]
    public int RabUnitId { get; set; }

    [StringLength(100)]
    public string InsertBy { get; set; }

    [StringLength(100)]
    public string UpdateBy { get; set; }

    public DateTimeOffset DateAdded { get; set; }

    public DateTimeOffset DateUpdate { get; set; }

    [ForeignKey(nameof(RabUnitId))]
    public virtual CommonCode RabUnit { get; set; }
}
