using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PermPostingMotherOrg
{

	public record DeletePermPostingMotherOrg(Int32 PermPostingId,Int32 EmployeeId): IRequest<ResultViewModel>;

}
