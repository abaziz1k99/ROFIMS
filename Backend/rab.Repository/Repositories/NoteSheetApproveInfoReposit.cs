
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class NoteSheetApproveInfoReposit: RepositoryBase<NoteSheetApproveInfo>, INoteSheetApproveInfo
	{
		public NoteSheetApproveInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
