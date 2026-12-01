using MediatR;
using ViewModels;

namespace Queries.Posting;

public record GetEmployeePostingProcessingStatusRequest(int EmployeeId) : IRequest<EmployeePostingProcessingStatusDto>;
