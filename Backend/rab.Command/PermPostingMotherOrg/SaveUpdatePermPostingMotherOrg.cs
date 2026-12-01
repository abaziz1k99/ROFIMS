using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PermPostingMotherOrg
{

	public record SaveUpdatePermPostingMotherOrg(Expression<Func<rab.Models.PermPostingMotherOrg,bool>>expression,rab.Models.PermPostingMotherOrg Model): IRequest<ResultViewModel>;

}
