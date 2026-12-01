#nullable enable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Join table mapping an EducationQualification CommonCode row to one or more
/// EducationalDepartment CommonCode rows. One row per (Qualification, Department) pair.
/// The CommonCode table itself is not modified.
/// </summary>
public partial class EducationQualificationDepartment
{
    [Key]
    public int Id { get; set; }

    /// <summary>CommonCode.CodeId of the EducationQualification.</summary>
    public int QualificationCodeId { get; set; }

    /// <summary>CommonCode.CodeId of the EducationalDepartment.</summary>
    public int DepartmentCodeId { get; set; }

    public int OrgId { get; set; }

    public bool Status { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; } = null!;

    public DateTimeOffset CreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; } = null!;

    public DateTimeOffset Lastupdate { get; set; }
}
