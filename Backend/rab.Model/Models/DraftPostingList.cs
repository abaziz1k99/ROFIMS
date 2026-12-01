#nullable disable
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Draft New/Inter Posting List. Created when members are sent from Supernumerary/Serving list.
/// </summary>
[Table("DraftPostingList")]
public class DraftPostingList
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string ListNo { get; set; }

    public DateOnly ListDate { get; set; }

    [Required]
    [StringLength(10)]
    public string PostingType { get; set; } // New | Inter

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }
}
