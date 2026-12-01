
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class PostingReceiveReposit : RepositoryBase<PostingReceive>, IPostingReceive
	{
		public PostingReceiveReposit(IServiceProvider provider) : base(provider)
		{
		}
	}
}
