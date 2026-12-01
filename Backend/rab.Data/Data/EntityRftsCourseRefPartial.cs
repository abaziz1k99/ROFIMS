using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Partial Entity - RFTS Course / Reference master DbSets.
/// </summary>
public partial class Entity
{
    public virtual DbSet<RftsCourseRef> RftsCourseRef { get; set; }
    public virtual DbSet<RftsCourseRefMember> RftsCourseRefMember { get; set; }
}
