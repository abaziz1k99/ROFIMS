using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.TrainingInstitute
{

	public record DeleteTrainingInstitute(Int32 TrainingInstituteId): IRequest<ResultViewModel>;

}
