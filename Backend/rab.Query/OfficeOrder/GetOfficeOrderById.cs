using MediatR;
using ViewModels;

namespace Queries.OfficeOrder;

public record GetOfficeOrderByIdRequest(int Id) : IRequest<GeneralNotesheetOfficeOrderWithDetailsDto>;
