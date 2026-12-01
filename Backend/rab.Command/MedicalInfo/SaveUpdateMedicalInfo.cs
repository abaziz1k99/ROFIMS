using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.MedicalInfo
{

	public record SaveUpdateMedicalInfo(Expression<Func<rab.Models.MedicalInfo,bool>>expression,rab.Models.MedicalInfo Model): IRequest<ResultViewModel>;

}
