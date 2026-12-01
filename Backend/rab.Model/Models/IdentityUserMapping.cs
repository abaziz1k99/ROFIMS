#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("IdentityUserMapping")]
public partial class IdentityUserMapping
{
    [Key]
    [StringLength(450)]
    public string IdentityUserId { get; set; }

    public int EmployeeId { get; set; }

    [StringLength(100)]
    public string InsertBy { get; set; }

    [StringLength(100)]
    public string UpdateBy { get; set; }

    public DateTimeOffset DateAdded { get; set; }

    public DateTimeOffset DateUpdate { get; set; }

    [ForeignKey(nameof(EmployeeId))]
    public virtual EmployeeInfo EmployeeInfo { get; set; }
}
