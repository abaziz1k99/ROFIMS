#nullable disable
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace rab.Models;

public partial class CorpsOfficeAssignedCorps
{
    [Key]
    public int DetailId { get; set; }

    public int CorpsOfficeId { get; set; }

    // References CommonCode.CodeId where CodeType = 'Corps'
    public int CorpsCodeId { get; set; }

    [JsonIgnore]
    [ForeignKey("CorpsOfficeId")]
    public virtual CorpsOffice CorpsOffice { get; set; }
}
