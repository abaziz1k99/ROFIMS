using System.Collections.Generic;
using MediatR;
using rab.Models;

namespace Queries.Posting;

public record GetPostingOrderEmployeesRequest(int PostingOrderMasterId) : IRequest<List<VwNewPostingOrderWithEmployees>>;
