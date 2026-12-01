using MediatR;
using System.Linq.Expressions;namespace Queries.MedicalInfo
{

	public record GetMedicalInfoOnCondition(Expression<Func<rab.Models.MedicalInfo, bool>> expression): IRequest<IQueryable<rab.Models.MedicalInfo>>;

}
