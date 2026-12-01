using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Partial Entity - Posting module DbSets.
/// </summary>
public partial class Entity
{
    public virtual DbSet<DraftPostingMaster> DraftPostingMaster { get; set; }
    public virtual DbSet<DraftPostingDetail> DraftPostingDetail { get; set; }
    public virtual DbSet<DraftPostingList> DraftPostingList { get; set; }
    public virtual DbSet<DraftPostingListMember> DraftPostingListMember { get; set; }
    public virtual DbSet<DraftPostingNoteSheet> DraftPostingNoteSheet { get; set; }
    public virtual DbSet<DraftPostingNoteSheetMember> DraftPostingNoteSheetMember { get; set; }
    public virtual DbSet<VwDraftPostingWithEmployees> VwDraftPostingWithEmployees { get; set; }
    public virtual DbSet<DraftInterPostingMaster> DraftInterPostingMaster { get; set; }
    public virtual DbSet<DraftInterPostingDetail> DraftInterPostingDetail { get; set; }
    public virtual DbSet<VwDraftInterPostingWithEmployees> VwDraftInterPostingWithEmployees { get; set; }
    public virtual DbSet<PostingReceive> PostingReceive { get; set; }
    public virtual DbSet<VwPostingReceiveWithEmployees> VwPostingReceiveWithEmployees { get; set; }
    public virtual DbSet<VwPendingPostingJoining> VwPendingPostingJoining { get; set; }
    public virtual DbSet<PostingOrderMaster> PostingOrderMaster { get; set; }
    public virtual DbSet<PostingOrderDetail> PostingOrderDetail { get; set; }
    public virtual DbSet<VwPostingOrderWithEmployees> VwPostingOrderWithEmployees { get; set; }
    public virtual DbSet<VwNewPostingOrderWithEmployees> VwNewPostingOrderWithEmployees { get; set; }
    public virtual DbSet<UserNotification> UserNotification { get; set; }
    public virtual DbSet<PermanentPostingMORecord> PermanentPostingMORecord { get; set; }
    public virtual DbSet<PermanentPostingJoineeDetail> PermanentPostingJoineeDetail { get; set; }
    public virtual DbSet<VwPermanentPostingMORecordList> VwPermanentPostingMORecordList { get; set; }
    public virtual DbSet<VwPermanentPostingJoineeDetailList> VwPermanentPostingJoineeDetailList { get; set; }
    public virtual DbSet<VwPermanentPostingCombinedReport> VwPermanentPostingCombinedReport { get; set; }
    public virtual DbSet<VwPostedOutServedReport> VwPostedOutServedReport { get; set; }
    public virtual DbSet<PostingMemberRemovalHistory> PostingMemberRemovalHistory { get; set; }
    public virtual DbSet<PermanentPostingMORecordLog> PermanentPostingMORecordLog { get; set; }
    public virtual DbSet<PermanentPostingJoineeDetailLog> PermanentPostingJoineeDetailLog { get; set; }
    public virtual DbSet<VwPostingMemberRemovalInfo> VwPostingMemberRemovalInfo { get; set; }
    public virtual DbSet<VwEmployeePostingProcessingStatus> VwEmployeePostingProcessingStatus { get; set; }
    public virtual DbSet<GeneralNotesheetOfficeOrder> GeneralNotesheetOfficeOrder { get; set; }
    public virtual DbSet<GeneralNotesheetOfficeOrderMember> GeneralNotesheetOfficeOrderMember { get; set; }
    public virtual DbSet<ExBdLeaveOfficeOrder> ExBdLeaveOfficeOrder { get; set; }
    public virtual DbSet<ExBdLeaveOfficeOrderDetailsView> VwExBdLeaveOfficeOrderDetails { get; set; }
    public virtual DbSet<ExBdLeaveClearance> ExBdLeaveClearance { get; set; }
    public virtual DbSet<ExBdLeaveClearanceDetailsView> VwExBdLeaveClearanceDetails { get; set; }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        // CRUD audit logging table (see EntityAuditPartial.cs).
        ConfigureAuditLog(modelBuilder);

        // Normalized movement-membership junction (see EntityMovementPartial.cs).
        ConfigureMovementEmployee(modelBuilder);

        modelBuilder.Entity<DraftPostingMaster>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
        });

        modelBuilder.Entity<DraftPostingDetail>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.HasOne(d => d.DraftPostingMaster)
                .WithMany()
                .HasForeignKey(d => d.DraftPostingMasterId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DraftPostingList>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
        });

        modelBuilder.Entity<DraftPostingListMember>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.HasOne(d => d.DraftPostingList)
                .WithMany()
                .HasForeignKey(d => d.DraftPostingListId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DraftPostingNoteSheet>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.HasOne(d => d.DraftPostingList)
                .WithMany()
                .HasForeignKey(d => d.DraftPostingListId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DraftPostingNoteSheetMember>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.HasOne(d => d.DraftPostingNoteSheet)
                .WithMany()
                .HasForeignKey(d => d.DraftPostingNoteSheetId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<NoteSheetInfo>(entity =>
        {
            // No FK constraint — DraftPostingMasterId stores IDs from
            // DraftPostingMaster (NewPosting) OR DraftInterPostingMaster (InterPosting).
        });

        modelBuilder.Entity<UserNotification>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<VwDraftPostingWithEmployees>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_DraftPostingWithEmployees");
        });

        // ── Inter Posting ────────────────────────────────────────────
        modelBuilder.Entity<DraftInterPostingMaster>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
        });

        modelBuilder.Entity<DraftInterPostingDetail>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.HasOne(d => d.DraftInterPostingMaster)
                .WithMany()
                .HasForeignKey(d => d.DraftInterPostingMasterId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VwDraftInterPostingWithEmployees>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_DraftInterPostingWithEmployees");
        });

        modelBuilder.Entity<PostingReceive>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
            // No FK constraints — DraftPostingMasterId/DraftPostingDetailId store IDs from
            // DraftPostingMaster/Detail (NewPosting) OR DraftInterPostingMaster/Detail (InterPosting).
        });

        modelBuilder.Entity<VwPostingReceiveWithEmployees>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_PostingReceiveWithEmployees");
        });

        modelBuilder.Entity<VwPendingPostingJoining>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_PendingPostingJoining");
        });

        modelBuilder.Entity<DraftCourseList>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
        });

        modelBuilder.Entity<DraftCourseListMember>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.HasOne(d => d.DraftCourseList)
                .WithMany()
                .HasForeignKey(d => d.DraftCourseListId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VwPostingOrderWithEmployees>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_PostingOrderWithEmployees");
        });

        modelBuilder.Entity<VwNewPostingOrderWithEmployees>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_NewPostingOrderWithEmployees");
        });

        modelBuilder.Entity<VwPostingMemberRemovalInfo>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_PostingMemberRemovalInfo");
        });

        modelBuilder.Entity<VwEmployeePostingProcessingStatus>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_EmployeePostingProcessingStatus");
        });

        // ── Posting Order ──────────────────────────────────────────
        modelBuilder.Entity<PostingOrderMaster>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.HasOne(d => d.NoteSheetInfo)
                .WithMany()
                .HasForeignKey(d => d.NoteSheetId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(d => d.RefPostingOrderMaster)
                .WithMany()
                .HasForeignKey(d => d.RefPostingOrderMasterId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PostingOrderDetail>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.InsertDate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.HasOne(d => d.PostingOrderMaster)
                .WithMany()
                .HasForeignKey(d => d.PostingOrderMasterId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(d => d.NoteSheetInfo)
                .WithMany()
                .HasForeignKey(d => d.NoteSheetId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.NoteSheetId, e.EmployeeId })
                .IsUnique()
                .HasFilter("[NoteSheetId] IS NOT NULL AND [IsDeleted] = 0")
                .HasDatabaseName("UX_PostingOrderDetail_NoteSheet_Employee");
        });

        // ── Permanent Posting MO Record ────────────────────────────
        modelBuilder.Entity<PermanentPostingMORecord>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Status).HasDefaultValue("Draft");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
        });

        modelBuilder.Entity<PermanentPostingJoineeDetail>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.HasOne<PermanentPostingMORecord>()
                .WithMany()
                .HasForeignKey(d => d.PermanentPostingMORecordId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VwPermanentPostingMORecordList>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_PermanentPostingMORecordList");
        });

        modelBuilder.Entity<VwPermanentPostingJoineeDetailList>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_PermanentPostingJoineeDetailList");
        });

        modelBuilder.Entity<VwPermanentPostingCombinedReport>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_PermanentPostingCombinedReport");
        });

        modelBuilder.Entity<VwPostedOutServedReport>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_PostedOutServedReport");
        });

        modelBuilder.Entity<PostingMemberRemovalHistory>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
        });

        // ── Permanent Posting Audit Logs ─────────────────────────
        modelBuilder.Entity<PermanentPostingMORecordLog>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ActionDate).HasDefaultValueSql("(sysdatetimeoffset())");
        });

        modelBuilder.Entity<PermanentPostingJoineeDetailLog>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ActionDate).HasDefaultValueSql("(sysdatetimeoffset())");
        });

        // ── Office Order ──────────────────────────────────────────
        modelBuilder.Entity<GeneralNotesheetOfficeOrder>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.HasOne(d => d.NoteSheetInfo)
                .WithMany()
                .HasForeignKey(d => d.NoteSheetId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(d => d.Members)
                .WithOne()
                .HasForeignKey(m => m.OfficeOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Members of an office order generated without a note sheet (see Deploy_GeneralOfficeOrder_WithoutNoteSheet.sql).
        modelBuilder.Entity<GeneralNotesheetOfficeOrderMember>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.HasIndex(e => e.OfficeOrderId).HasDatabaseName("IX_GnOoMember_OfficeOrderId");
            entity.HasIndex(e => new { e.OfficeOrderId, e.EmployeeId }).IsUnique().HasDatabaseName("UX_GnOoMember_Order_Emp");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.Lastupdate).HasDefaultValueSql("(sysdatetimeoffset())");
        });

        // ── Ex-BD Leave Office Order ─────────────────────────────
        modelBuilder.Entity<ExBdLeaveOfficeOrder>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.HasOne(d => d.NoteSheetInfo)
                .WithMany()
                .HasForeignKey(d => d.NoteSheetId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExBdLeaveOfficeOrderDetailsView>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_ExBdLeaveOfficeOrderDetails");
        });

        // ── Ex-BD Leave Clearance ───────────────────────────────
        modelBuilder.Entity<ExBdLeaveClearance>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.HasOne(d => d.NoteSheetInfo)
                .WithMany()
                .HasForeignKey(d => d.NoteSheetId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExBdLeaveClearanceDetailsView>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_ExBdLeaveClearanceDetails");
        });
        ConfigureOrganizationScope(modelBuilder);
    }
}
