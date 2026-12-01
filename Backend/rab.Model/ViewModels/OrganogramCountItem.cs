namespace ViewModels;

/// <summary>
/// Rollup count of serving members (PostingStatus = Servings) per CommonCode org node.
/// </summary>
public class OrganogramCountItem
{
    public int CodeId { get; set; }
    public int ServingCount { get; set; }
}
