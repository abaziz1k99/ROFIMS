namespace ViewModels;

public class PermanentPostingJoineeDetailFilterRequest
{
    /// <summary>Free-text search applied to ServiceId, NameBangla, JoiningOrderNo (contains).</summary>
    public string SearchText { get; set; }

    /// <summary>Filter by entry status: null = all, true = entry completed, false = entry pending.</summary>
    public bool? IsAddedInNewJoineeDataEntry { get; set; }

    /// <summary>Inclusive lower bound on JoiningOrderDate.</summary>
    public DateOnly? DateFrom { get; set; }

    /// <summary>Inclusive upper bound on JoiningOrderDate.</summary>
    public DateOnly? DateTo { get; set; }

    /// <summary>Inclusive lower bound on PossibleJoiningDate.</summary>
    public DateOnly? PossibleJoiningDateFrom { get; set; }

    /// <summary>Inclusive upper bound on PossibleJoiningDate.</summary>
    public DateOnly? PossibleJoiningDateTo { get; set; }

    /// <summary>Joinee's Mother Organization — matches ANY of the given OrgIds.</summary>
    public List<int> MotherOrgIds { get; set; }

    /// <summary>Joinee's Member Type — matches ANY of the given CommonCode ids.</summary>
    public List<int> MemberTypeIds { get; set; }

    /// <summary>Joinee's Rank (MotherOrgRank CommonCode id). Mutually exclusive with <see cref="RabRankEquivalentId"/>.</summary>
    public int? RankId { get; set; }

    /// <summary>
    /// Universal RAB rank tier (EquivalentName CommonCode id) — matches joinees whose
    /// Mother Org Rank maps to this tier through the RankEquivalent table.
    /// </summary>
    public int? RabRankEquivalentId { get; set; }

    /// <summary>Joinee's Corps — matches ANY of the given CommonCode ids.</summary>
    public List<int> CorpsIds { get; set; }

    /// <summary>Joinee's Trade — matches ANY of the given CommonCode ids.</summary>
    public List<int> TradeIds { get; set; }
}

public class PermanentPostingJoineeDetailPaginatedFilterRequest
{
    public Pagination Pagination { get; set; }
    public PermanentPostingJoineeDetailFilterRequest Filter { get; set; }
}
