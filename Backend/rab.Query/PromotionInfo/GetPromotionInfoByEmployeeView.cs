using MediatR;
using rab.Models;

namespace Queries.PromotionInfo;

public record GetPromotionInfoByEmployeeView(int EmployeeId) : IRequest<List<PromotionInfoByEmployeeView>>;
