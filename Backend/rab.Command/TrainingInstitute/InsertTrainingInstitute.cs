using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.TrainingInstitute
{

	public record InsertTrainingInstitute(rab.Models.TrainingInstitute Model): IRequest<ResultViewModel>;

}
