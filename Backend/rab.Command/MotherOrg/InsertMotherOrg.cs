using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.MotherOrg
{

	public record InsertMotherOrg(rab.Models.MotherOrg Model): IRequest<ResultViewModel>;

}
