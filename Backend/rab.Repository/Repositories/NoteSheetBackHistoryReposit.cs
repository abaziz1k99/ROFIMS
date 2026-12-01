using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class NoteSheetBackHistoryReposit : RepositoryBase<NoteSheetBackHistory>, INoteSheetBackHistory
    {
        public NoteSheetBackHistoryReposit(IServiceProvider provider) : base(provider)
        {
        }
    }
}
