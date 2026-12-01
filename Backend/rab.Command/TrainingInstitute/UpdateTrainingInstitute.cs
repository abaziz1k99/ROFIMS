using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.TrainingInstitute
{

	public record UpdateTrainingInstitute(rab.Models.TrainingInstitute Model): IRequest<ResultViewModel>;

}
