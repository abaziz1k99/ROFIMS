
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class NoteSheetNumberConfigReposit : RepositoryBase<NoteSheetNumberConfig>, INoteSheetNumberConfig
	{
		public NoteSheetNumberConfigReposit(IServiceProvider provider) : base(provider)
		{
		}
	}
}
