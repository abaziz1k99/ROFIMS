using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.FamilyInfo
{

	public record UpdateFamilyInfo(rab.Models.FamilyInfo Model): IRequest<ResultViewModel>;

}
