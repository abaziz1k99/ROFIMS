
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class PostingOrderNumberConfigReposit : RepositoryBase<PostingOrderNumberConfig>, IPostingOrderNumberConfig
	{
		public PostingOrderNumberConfigReposit(IServiceProvider provider) : base(provider)
		{
		}
	}
}
