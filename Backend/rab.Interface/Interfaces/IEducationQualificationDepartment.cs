using System.Collections.Generic;
using System.Threading.Tasks;
using rab.Models;
using ViewModels;

namespace Interfaces
{
    public interface IEducationQualificationDepartment : IRepositoryBase<EducationQualificationDepartment>
    {
        /// <summary>
        /// Replace-set: removes all existing rows for the given qualification and
        /// inserts the supplied rows in a single transaction.
        /// </summary>
        Task<ResultViewModel> ReplaceForQualificationAsync(int qualificationCodeId, List<EducationQualificationDepartment> rows);
    }
}
