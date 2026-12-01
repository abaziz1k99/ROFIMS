using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.ForeignVisitFamilyInfo
{

	public record UpdateForeignVisitFamilyInfo(rab.Models.ForeignVisitFamilyInfo Model): IRequest<ResultViewModel>;

}
