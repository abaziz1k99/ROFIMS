
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class NoteSheetInfoReposit: RepositoryBase<NoteSheetInfo>, INoteSheetInfo
	{
		public NoteSheetInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
