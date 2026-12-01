using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class NoteSheetTemplateReposit : RepositoryBase<NoteSheetTemplate>, INoteSheetTemplate
    {
        public NoteSheetTemplateReposit(IServiceProvider provider) : base(provider)
        {
        }
    }
}
