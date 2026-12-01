using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.EducationQualificationDepartment;

namespace Handler.EducationQualificationDepartment
{
    public class GetAllEducationQualificationDepartmentHandler
        : IRequestHandler<GetAllEducationQualificationDepartment, IQueryable<rab.Models.EducationQualificationDepartment>>
    {
        private readonly IEducationQualificationDepartment _repo;

        public GetAllEducationQualificationDepartmentHandler(IEducationQualificationDepartment repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.EducationQualificationDepartment>> Handle(GetAllEducationQualificationDepartment request, CancellationToken cancellationToken)
        {
            return await _repo.FindAllAsync();
        }
    }
}
