#nullable disable
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Member selected onto an <see cref="RftsCourseRef"/>. Mirrors
/// <see cref="DraftCourseListMember"/>: the display fields are snapshotted at
/// selection time so the list still reads correctly if the employee record
/// changes later.
/// </summary>
[Table("RftsCourseRefMember")]
public class RftsCourseRefMember
{
    [Key]
    public int Id { get; set; }

    public int RftsCourseRefId { get; set; }
    [ForeignKey(nameof(RftsCourseRefId))]
    public virtual RftsCourseRef RftsCourseRef { get; set; }

    public int EmployeeId { get; set; }

    [StringLength(50)]
    public string ServiceId { get; set; }

    [StringLength(50)]
    public string RabId { get; set; }

    [StringLength(200)]
    public string FullNameEN { get; set; }

    [StringLength(100)]
    public string RankName { get; set; }

    [StringLength(100)]
    public string CorpsName { get; set; }

    [StringLength(100)]
    public string TradeName { get; set; }

    [StringLength(200)]
    public string MotherUnitName { get; set; }
}
