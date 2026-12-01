
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class NoteSheetApproverConfigReposit : RepositoryBase<NoteSheetApproverConfig>, INoteSheetApproverConfig
	{
		public NoteSheetApproverConfigReposit(IServiceProvider provider) : base(provider)
		{
		}
	}
}
