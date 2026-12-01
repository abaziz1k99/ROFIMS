#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

public partial class RftsTraining
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int? CourseType { get; set; }

    public int? CourseName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string CourseNo { get; set; }

    public int? TrainingInstitueName { get; set; }

    public DateOnly? DateFrom { get; set; }

    public DateOnly? DateTo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Result { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Auth { get; set; }

    [StringLength(450)]
    public string Remarks { get; set; }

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

    /// <summary>JSON array of { FileId, fileName } from FileInformation.</summary>
    public string FilesReferences { get; set; }
}
