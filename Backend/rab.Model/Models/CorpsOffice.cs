#nullable disable
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

public partial class CorpsOffice
{
    [Key]
    public int CorpsOfficeId { get; set; }

    public int OrgId { get; set; }

    public int Authorization { get; set; }

    [Required]
    [StringLength(200)]
    public string OfficeNameEN { get; set; }

    [Required]
    [StringLength(200)]
    public string OfficeNameBN { get; set; }

    public bool Status { get; set; } = true;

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

    public virtual ICollection<CorpsOfficeAssignedCorps> AssignedCorps { get; set; } = new List<CorpsOfficeAssignedCorps>();

    // Member Types — CommonCode.CodeId where CodeType = 'EmployeeType' (multi-select).
    public virtual ICollection<CorpsOfficeAssignedMemberType> AssignedMemberTypes { get; set; } = new List<CorpsOfficeAssignedMemberType>();
}
