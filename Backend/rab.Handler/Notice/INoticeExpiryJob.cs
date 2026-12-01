using System.Threading.Tasks;
using Hangfire;

namespace Handler.Notice
{
	/// <summary>Hangfire job that deactivates a notice when its ExpireDate passes.</summary>
	public interface INoticeExpiryJob
	{
		Task ApplyAsync(int noticeId, IJobCancellationToken cancellationToken);
	}
}
