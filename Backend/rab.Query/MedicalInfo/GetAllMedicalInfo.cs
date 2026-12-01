using MediatR;
using System.Linq.Expressions;namespace Queries.MedicalInfo
{

	public record GetAllMedicalInfo(): IRequest<IQueryable<rab.Models.MedicalInfo>>;

}
