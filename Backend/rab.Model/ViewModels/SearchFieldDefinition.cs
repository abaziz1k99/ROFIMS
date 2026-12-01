using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ViewModels;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SearchCategory
{
    Employee,
    OfficeManagement
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SearchFieldType
{
    Text,
    ExactId,
    DateRange
}

public class SearchFieldDefinition
{
    public string FieldKey { get; set; }
    public string DisplayLabel { get; set; }
    public string DisplayLabelBN { get; set; }
    public SearchFieldType FieldType { get; set; }
    public SearchCategory Category { get; set; }
    /// <summary>
    /// The C# property name on the view entity used for building WHERE clauses.
    /// </summary>
    public string EntityProperty { get; set; }
    /// <summary>
    /// For ExactId fields backed by CommonCode, the CodeType to load dropdown options.
    /// Null for text/date fields or fields with custom option sources.
    /// </summary>
    public string CodeType { get; set; }
    /// <summary>
    /// When true, the ExactId field uses string matching instead of int matching
    /// (e.g., RecordType, Status in office search).
    /// </summary>
    public bool IsStringId { get; set; }
    /// <summary>
    /// Pre-defined options for ExactId fields that don't use CommonCode.
    /// Populated by the handler for the frontend.
    /// </summary>
    public List<FieldOption> Options { get; set; }
}

public class FieldOption
{
    public string Label { get; set; }
    public object Value { get; set; }
}
