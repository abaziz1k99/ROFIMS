#nullable disable
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace rab.Models;

/// <summary>
/// A Mother Org unit (a MotherOrg row with ParentOrg set) that a given
/// <see cref="MotherOrgOfficeHead"/> presides over.
/// </summary>
public partial class MotherOrgOfficeHeadUnit
{
    [Key]
    public int Id { get; set; }

    public int OrgHeadId { get; set; }

    /// <summary>The unit (a MotherOrg row with ParentOrg != null).</summary>
    public int UnitOrgId { get; set; }

    [JsonIgnore]
    [ForeignKey("OrgHeadId")]
    public virtual MotherOrgOfficeHead OfficeHead { get; set; }
}
