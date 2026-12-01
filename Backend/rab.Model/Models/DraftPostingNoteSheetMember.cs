#nullable disable
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Member in a Draft Posting Note-Sheet. TransferUnitId set when finalized.
/// </summary>
[Table("DraftPostingNoteSheetMember")]
public class DraftPostingNoteSheetMember
{
    [Key]
    public int Id { get; set; }

    public int DraftPostingNoteSheetId { get; set; }
    [ForeignKey(nameof(DraftPostingNoteSheetId))]
    public virtual DraftPostingNoteSheet DraftPostingNoteSheet { get; set; }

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

    [StringLength(200)]
    public string RabUnit { get; set; }

    public System.DateOnly? JoiningDate { get; set; }

    [StringLength(200)]
    public string HomeDistrictName { get; set; }

    public int? TransferUnitId { get; set; }

    [StringLength(200)]
    public string TransferUnitName { get; set; }
}
