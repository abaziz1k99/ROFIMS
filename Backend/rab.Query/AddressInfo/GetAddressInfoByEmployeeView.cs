using MediatR;
using rab.Models;

namespace Queries.AddressInfo;

public record GetAddressInfoByEmployeeView(int EmployeeId) : IRequest<List<AddressInfoByEmployeeView>>;
