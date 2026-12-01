using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PermPostingMotherOrg
{

	public record UpdatePermPostingMotherOrg(rab.Models.PermPostingMotherOrg Model): IRequest<ResultViewModel>;

}
