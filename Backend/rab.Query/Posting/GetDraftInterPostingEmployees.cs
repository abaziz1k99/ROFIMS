using MediatR;
using rab.Models;

namespace Queries.Posting;

public record GetDraftInterPostingEmployeesRequest(int DraftInterPostingMasterId) : IRequest<List<VwDraftInterPostingWithEmployees>>;
