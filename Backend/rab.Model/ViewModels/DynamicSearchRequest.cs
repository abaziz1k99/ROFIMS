using System;
using System.Collections.Generic;

namespace ViewModels;

public class DynamicSearchCriterion
{
    public string FieldKey { get; set; }
    /// <summary>Search value for Text fields (Contains match).</summary>
    public string TextValue { get; set; }
    /// <summary>Search value for ExactId fields backed by int FK.</summary>
    public int? IdValue { get; set; }
    /// <summary>Multi-value variant of <see cref="IdValue"/>: match if the
    /// row's FK is IN this list. Used by callers like the Corps / Trade
    /// "N/A" bundle where one UI option collapses several CommonCode rows.
    /// When both IdValue and IdValues are set, IdValues wins.</summary>
    public List<int> IdValues { get; set; }
    /// <summary>Search value for ExactId fields backed by string (RecordType, Status).</summary>
    public string StringIdValue { get; set; }
    /// <summary>Range start for DateRange fields.</summary>
    public DateOnly? DateFrom { get; set; }
    /// <summary>Range end for DateRange fields.</summary>
    public DateOnly? DateTo { get; set; }
}

public class DynamicSearchRequest
{
    /// <summary>"Employee" or "OfficeManagement".</summary>
    public string Category { get; set; }
    public Pagination Pagination { get; set; }
    public List<DynamicSearchCriterion> Criteria { get; set; } = new();
    /// <summary>Employee category only: "Servings", "ExMember", or null for all.</summary>
    public string PostingStatusFilter { get; set; }

    public SearchCategory GetCategory() =>
        string.Equals(Category, "OfficeManagement", StringComparison.OrdinalIgnoreCase)
            ? SearchCategory.OfficeManagement
            : SearchCategory.Employee;
}
