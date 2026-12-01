using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Partial Entity - Movement module DbSets / configuration.
/// </summary>
public partial class Entity
{
    public virtual DbSet<MovementEmployee> MovementEmployee { get; set; }

    /// <summary>
    /// Configures the normalized movement-membership junction table. Called from
    /// OnModelCreatingPartial (EntityPostingPartial.cs), mirroring ConfigureAuditLog.
    /// </summary>
    private void ConfigureMovementEmployee(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MovementEmployee>(entity =>
        {
            entity.HasKey(e => new { e.MovementId, e.EmployeeId });

            // Reverse lookup ("movements for an employee").
            entity.HasIndex(e => e.EmployeeId);

            entity.HasOne<MovementInfo>()
                .WithMany()
                .HasForeignKey(e => e.MovementId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
