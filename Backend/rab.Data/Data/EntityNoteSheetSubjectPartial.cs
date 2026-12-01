using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Partial Entity - NoteSheetSubject master (basic-setup) DbSet.
/// </summary>
public partial class Entity
{
    public virtual DbSet<NoteSheetSubject> NoteSheetSubject { get; set; }
}
