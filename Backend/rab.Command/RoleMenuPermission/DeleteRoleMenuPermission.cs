using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RoleMenuPermission
{

	public record DeleteRoleMenuPermission(Int64 Id): IRequest<ResultViewModel>;

}
