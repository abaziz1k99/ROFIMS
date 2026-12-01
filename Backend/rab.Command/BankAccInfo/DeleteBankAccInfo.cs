using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.BankAccInfo
{

	public record DeleteBankAccInfo(Int32 EmployeeId,Int32 BankInfoId): IRequest<ResultViewModel>;

}
