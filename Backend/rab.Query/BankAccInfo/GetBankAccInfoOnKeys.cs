using MediatR;
using System.Linq.Expressions;namespace Queries.BankAccInfo
{

	public record GetBankAccInfoOnKeys(Int32 EmployeeId,Int32 BankInfoId): IRequest<IQueryable<rab.Models.BankAccInfo>>;

}
