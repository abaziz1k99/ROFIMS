using MediatR;
using rab.Models;

namespace Queries.MOServHistory;

public record GetMOServHistoryByEmployeeView(int EmployeeId) : IRequest<List<MOServHistoryByEmployeeView>>;
