using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;
using Identity.Models;

namespace Data
{

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        public DbSet<LoginAudit> LoginAudits { get; set; }
        public DbSet<SessionPolicy> SessionPolicies { get; set; }
        public DbSet<RoleUserAccessRule> RoleUserAccessRules { get; set; }
        public DbSet<rab.Models.IdentityUserOrganizationAccess> OrganizationAccesses { get; set; }
        public DbSet<rab.Models.MotherOrg> MotherOrganizations { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ApplicationUser>().HasMany(u => u.OrganizationAccesses).WithOne()
                .HasForeignKey(a => a.IdentityUserId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<rab.Models.MotherOrg>().ToTable("MotherOrg");
            builder.Entity<rab.Models.IdentityUserOrganizationAccess>(entity =>
            {
                entity.ToTable("IdentityUserOrganizationAccess");
                entity.HasIndex(x => new { x.IdentityUserId, x.OrganizationId }).IsUnique();
                entity.HasOne(x => x.Organization).WithMany().HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);
            });

            // Persist ApplicationRole.CanResetRoleIds (string[]) as a JSON string in the column.
            // Storage stays nvarchar(max); C# code sees it as a real array.
            var converter = new ValueConverter<string[], string>(
                v => JsonSerializer.Serialize(v ?? System.Array.Empty<string>(), (JsonSerializerOptions)null),
                v => string.IsNullOrWhiteSpace(v)
                    ? System.Array.Empty<string>()
                    : (JsonSerializer.Deserialize<string[]>(v, (JsonSerializerOptions)null) ?? System.Array.Empty<string>())
            );

            var comparer = new ValueComparer<string[]>(
                (a, b) => (a ?? System.Array.Empty<string>()).SequenceEqual(b ?? System.Array.Empty<string>()),
                v => v == null
                    ? 0
                    : v.Aggregate(0, (h, s) => System.HashCode.Combine(h, s == null ? 0 : s.GetHashCode())),
                v => v == null ? null : v.ToArray()
            );

            builder.Entity<ApplicationRole>()
                .Property(r => r.CanResetRoleIds)
                .HasConversion(converter, comparer);

            // Table created by rofims/create-RoleUserAccessRules-table.sql.
            builder.Entity<RoleUserAccessRule>(e =>
            {
                e.ToTable("RoleUserAccessRules");
                e.HasIndex(r => new { r.RoleId, r.TargetRoleId }).IsUnique();
            });
        }
    }
}
