using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.ExBdLeaveOfficeOrder;

public record GetExBdLeaveOfficeOrderMastersRequest : IRequest<List<ExBdLeaveOfficeOrderDto>>;
