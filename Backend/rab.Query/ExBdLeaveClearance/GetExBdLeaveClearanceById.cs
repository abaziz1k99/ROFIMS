using MediatR;
using ViewModels;

namespace Queries.ExBdLeaveClearance;

public record GetExBdLeaveClearanceByIdRequest(int Id) : IRequest<ExBdLeaveClearanceWithDetailsDto>;
