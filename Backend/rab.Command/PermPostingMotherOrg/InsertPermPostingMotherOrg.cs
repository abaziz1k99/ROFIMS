using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PermPostingMotherOrg
{

	public record InsertPermPostingMotherOrg(rab.Models.PermPostingMotherOrg Model): IRequest<ResultViewModel>;

}
