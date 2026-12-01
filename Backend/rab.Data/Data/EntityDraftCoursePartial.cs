using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Partial Entity - Draft Course module DbSets.
/// </summary>
public partial class Entity
{
    public virtual DbSet<DraftCourseList> DraftCourseList { get; set; }
    public virtual DbSet<DraftCourseListMember> DraftCourseListMember { get; set; }
    public virtual DbSet<RftsTraining> RftsTraining { get; set; }

}
