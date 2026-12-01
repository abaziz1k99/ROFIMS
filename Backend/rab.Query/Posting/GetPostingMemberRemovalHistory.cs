using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.Posting;

/// <summary>Get all removal history entries for a given draft posting master, enriched with employee display info.</summary>
public record GetPostingMemberRemovalHistoryRequest(
    int DraftPostingMasterId,
    bool IsInterPosting
) : IRequest<List<PostingMemberRemovalHistoryVm>>;
