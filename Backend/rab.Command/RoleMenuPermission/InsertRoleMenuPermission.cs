using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RoleMenuPermission
{

	public record InsertRoleMenuPermission(rab.Models.RoleMenuPermission Model): IRequest<ResultViewModel>;

}
