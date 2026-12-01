using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("FileInformation")]
public class FileInformation
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int FileID { get; set; }

    [Required]
    [StringLength(255)]
    public string FileName { get; set; }

    [Required]
    [StringLength(1024)]
    public string FilePath { get; set; }

    public long? FileSize { get; set; }

    [StringLength(50)]
    public string FileType { get; set; }

    public byte[] FileByte { get; set; }

    public Guid? CorrelationId { get; set; }

    [StringLength(100)]
    public string CreatedBy { get; set; }

    [Column(TypeName = "datetimeoffset(7)")]
    public DateTimeOffset CreatedDate { get; set; }

    [StringLength(100)]
    public string LastUpdatedBy { get; set; }

    [Column(TypeName = "datetimeoffset(7)")]
    public DateTimeOffset LastUpdate { get; set; }
}
