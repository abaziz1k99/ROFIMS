using MediatR;
using rab.Models;

namespace Queries.BankAccInfo;

public record GetBankAccInfoByEmployeeView(int EmployeeId) : IRequest<List<BankAccInfoByEmployeeView>>;
