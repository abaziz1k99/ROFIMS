namespace rab.Models;

/// <summary>Unfiltered ownership index used to reject mixed/out-of-scope documents as a whole.</summary>
public sealed class OrganizationDocumentSubject
{
    public string DocumentType { get; set; }
    public int DocumentId { get; set; }
    public int SubjectEmployeeId { get; set; }
}
