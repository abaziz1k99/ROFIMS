using MediatR;
using rab.Models;

namespace Queries.PostingReceive;

public record GetPostingReceiveHistoryRequest(
    int? DraftPostingMasterId = null,
    int? PostingOrderMasterId = null
) : IRequest<List<VwPostingReceiveWithEmployees>>;
