#nullable disable
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace rab.Models;

public partial class NoteSheetApproverConfigDetail
{
    [Key]
    public int DetailId { get; set; }

    public int ConfigId { get; set; }

    [Required]
    [StringLength(50)]
    public string RoleType { get; set; }

    public int EmployeeId { get; set; }

    [JsonIgnore]
    [ForeignKey("ConfigId")]
    public virtual NoteSheetApproverConfig Config { get; set; }
}
