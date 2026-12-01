#nullable disable
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

public partial class CalendarEventInfo
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CalendarEventId { get; set; }

    [Required]
    [StringLength(500)]
    public string Title { get; set; }

    public DateTimeOffset StartDate { get; set; }

    public DateTimeOffset? EndDate { get; set; }

    public bool AllDay { get; set; }

    [StringLength(2000)]
    public string Description { get; set; }

    [StringLength(200)]
    public string Reminder { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string EventType { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Color { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; }

    public DateTimeOffset Lastupdate { get; set; }
}
