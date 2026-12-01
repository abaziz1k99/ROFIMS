namespace ViewModels;

/// <summary>Outcome for a single Excel data row in the bulk employee import.</summary>
public class EmployeeImportRowResult
{
    /// <summary>1-based row number as it appears in the Excel sheet (header excluded).</summary>
    public int RowNumber { get; set; }

    public string ServiceId { get; set; }

    public string RABID { get; set; }

    public string FullNameEN { get; set; }

    /// <summary>"Inserted", "Skipped" (duplicate) or "Failed" (validation/db error).</summary>
    public string Status { get; set; }

    /// <summary>Generated EmployeeID when inserted; null otherwise.</summary>
    public int? EmployeeID { get; set; }

    /// <summary>Reason for Skipped/Failed; empty for Inserted.</summary>
    public string Message { get; set; }
}

/// <summary>Aggregate result of a bulk employee import.</summary>
public class EmployeeImportResult
{
    public int TotalRows { get; set; }
    public int InsertedCount { get; set; }
    public int SkippedCount { get; set; }
    public int FailedCount { get; set; }
    public List<EmployeeImportRowResult> Rows { get; set; } = new();
}
