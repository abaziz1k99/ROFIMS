using MediatR;
using System.Linq.Expressions;namespace Queries.TrainingInstitute
{

	public record GetTrainingInstituteOnCondition(Expression<Func<rab.Models.TrainingInstitute, bool>> expression): IRequest<IQueryable<rab.Models.TrainingInstitute>>;

}
