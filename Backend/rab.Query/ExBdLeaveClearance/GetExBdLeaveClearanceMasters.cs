using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.ExBdLeaveClearance;

public record GetExBdLeaveClearanceMastersRequest : IRequest<List<ExBdLeaveClearanceDto>>;
