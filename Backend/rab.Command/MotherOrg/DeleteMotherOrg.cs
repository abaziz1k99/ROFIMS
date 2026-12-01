using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.MotherOrg
{

	public record DeleteMotherOrg(Int32 OrgId): IRequest<ResultViewModel>;

}
