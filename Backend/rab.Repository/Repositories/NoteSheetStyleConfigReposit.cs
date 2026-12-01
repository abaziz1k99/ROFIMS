
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class NoteSheetStyleConfigReposit : RepositoryBase<NoteSheetStyleConfig>, INoteSheetStyleConfig
	{
		public NoteSheetStyleConfigReposit(IServiceProvider provider) : base(provider)
		{
		}
	}
}
