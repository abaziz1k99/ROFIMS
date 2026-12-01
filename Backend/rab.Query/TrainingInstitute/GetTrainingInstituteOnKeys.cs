using MediatR;
using System.Linq.Expressions;namespace Queries.TrainingInstitute
{

	public record GetTrainingInstituteOnKeys(Int32 TrainingInstituteId): IRequest<IQueryable<rab.Models.TrainingInstitute>>;

}
