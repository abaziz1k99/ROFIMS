using MediatR;
using System.Linq.Expressions;namespace Queries.TrainingInstitute
{

	public record GetAllTrainingInstitute(): IRequest<IQueryable<rab.Models.TrainingInstitute>>;

}
