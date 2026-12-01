using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class NoteSheetReferenceEmployeeReposit : RepositoryBase<NoteSheetReferenceEmployee>, INoteSheetReferenceEmployee
    {
        public NoteSheetReferenceEmployeeReposit(IServiceProvider provider) : base(provider)
        {
        }
    }
}
