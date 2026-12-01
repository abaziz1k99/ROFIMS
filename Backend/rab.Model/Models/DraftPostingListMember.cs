#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Member in a Draft Posting List. Removed when added to Note-Sheet.
/// </summary>
[Table("DraftPostingListMember")]
public class DraftPostingListMember
{
    [Key]
    public int Id { get; set; }

    public int DraftPostingListId { get; set; }
    [ForeignKey(nameof(DraftPostingListId))]
    public virtual DraftPostingList DraftPostingList { get; set; }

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

    public DateOnly? JoiningDate { get; set; }

    [StringLength(50)]
    public string RelieverServiceId { get; set; }
}
