
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class RabIdSerialReposit: RepositoryBase<RabIdSerial>, IRabIdSerial
	{
		public RabIdSerialReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
