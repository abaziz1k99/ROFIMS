using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.EducationInfo
{

	public record InsertEducationInfo(rab.Models.EducationInfo Model): IRequest<ResultViewModel>;

}
