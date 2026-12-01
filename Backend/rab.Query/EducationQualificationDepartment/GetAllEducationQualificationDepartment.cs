using MediatR;
using System.Linq;

namespace Queries.EducationQualificationDepartment
{
    public record GetAllEducationQualificationDepartment()
        : IRequest<IQueryable<rab.Models.EducationQualificationDepartment>>;
}
