using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("IdentityUserOrganizationAccess")]
public class IdentityUserOrganizationAccess
{
    public int Id { get; set; }
    [Required, StringLength(450)]
    public string IdentityUserId { get; set; }
    public int OrganizationId { get; set; }
    [StringLength(100)]
    public string InsertBy { get; set; }
    [StringLength(100)]
    public string UpdateBy { get; set; }
    public DateTimeOffset DateAdded { get; set; }
    public DateTimeOffset DateUpdate { get; set; }
    public MotherOrg Organization { get; set; }
}

/// <summary>Request-scoped state. Restricted with zero effective IDs means no access.</summary>
public sealed class OrganizationDataScope
{
    public string UserId { get; set; }
    public string Actor { get; set; }
    public string UserName { get; set; }
    public bool IsRestricted { get; set; }
    public int[] OrganizationIds { get; set; } = [];
}
