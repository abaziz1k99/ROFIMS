
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class MovementLetterNumberConfigReposit : RepositoryBase<MovementLetterNumberConfig>, IMovementLetterNumberConfig
	{
		public MovementLetterNumberConfigReposit(IServiceProvider provider) : base(provider)
		{
		}
	}
}
