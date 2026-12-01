using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.TrainingInstitute
{

	public record SaveUpdateTrainingInstitute(Expression<Func<rab.Models.TrainingInstitute,bool>>expression,rab.Models.TrainingInstitute Model): IRequest<ResultViewModel>;

}
