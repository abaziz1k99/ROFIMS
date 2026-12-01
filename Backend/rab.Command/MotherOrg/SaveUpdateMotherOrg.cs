using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.MotherOrg
{

	public record SaveUpdateMotherOrg(Expression<Func<rab.Models.MotherOrg,bool>>expression,rab.Models.MotherOrg Model): IRequest<ResultViewModel>;

}
