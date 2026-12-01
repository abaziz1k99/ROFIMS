using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RoleMenuPermission
{

	public record SaveUpdateRoleMenuPermission(Expression<Func<rab.Models.RoleMenuPermission,bool>>expression,rab.Models.RoleMenuPermission Model): IRequest<ResultViewModel>;

}
