using MediatR;
using ViewModels;

namespace Queries.ExBdLeaveOfficeOrder;

public record GetExBdLeaveOfficeOrderByIdRequest(int Id) : IRequest<ExBdLeaveOfficeOrderWithDetailsDto>;
