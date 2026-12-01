#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

public partial class OnulipiConfig
{
    [Key]
    public int ConfigId { get; set; }

    [Required]
    [StringLength(50)]
    public string PostingType { get; set; }

    // Serial-ordered Bangla list as JSON: [{ "serial": 1, "text": "..." }, ...]
    [Required]
    public string OnulipiJsonBN { get; set; }

    // Serial-ordered English list as JSON: [{ "serial": 1, "text": "..." }, ...]
    [Required]
    public string OnulipiJsonEN { get; set; }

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
}
