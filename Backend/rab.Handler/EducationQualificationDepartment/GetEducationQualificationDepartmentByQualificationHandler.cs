using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.EducationQualificationDepartment;

namespace Handler.EducationQualificationDepartment
{
    public class GetEducationQualificationDepartmentByQualificationHandler
        : IRequestHandler<GetEducationQualificationDepartmentByQualification, IQueryable<rab.Models.EducationQualificationDepartment>>
    {
        private readonly IEducationQualificationDepartment _repo;

        public GetEducationQualificationDepartmentByQualificationHandler(IEducationQualificationDepartment repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.EducationQualificationDepartment>> Handle(GetEducationQualificationDepartmentByQualification request, CancellationToken cancellationToken)
        {
            return await _repo.FindByConditionAsync(x => x.QualificationCodeId == request.QualificationCodeId);
        }
    }
}
