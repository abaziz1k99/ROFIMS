#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_EmployeeDocumentReferences.
/// One row per file reference from PersonalInfo, EmployeeInfo, PreviousRABServiceInfo, etc.
/// Files are stored under FileStorage:FilePath; download via FileInformation/Download/{fileId}.
/// </summary>
[Table("vw_EmployeeDocumentReferences")]
public class EmployeeDocumentReferenceItem
{
    public int EmployeeID { get; set; }
    public string SourceTable { get; set; }
    public int FileId { get; set; }

    [Column("fileName")]
    public string FileName { get; set; }
}
