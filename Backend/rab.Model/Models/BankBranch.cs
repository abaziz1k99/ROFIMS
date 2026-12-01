#nullable enable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

public partial class BankBranch
{
    [Key]
    public int BankBranchId { get; set; }

    public int BankId { get; set; }

    [StringLength(100)]
    public string? BranchNameEN { get; set; }

    [StringLength(100)]
    public string? BranchNameBN { get; set; }

    [StringLength(255)]
    public string? RoutingNumber { get; set; }

    [StringLength(255)]
    public string? Location { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; } = null!;

    public DateTimeOffset CreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; } = null!;

    public DateTimeOffset Lastupdate { get; set; }

    [ForeignKey(nameof(BankId))]
    [InverseProperty("BankBranches")]
    public virtual Bank? Bank { get; set; }
}
