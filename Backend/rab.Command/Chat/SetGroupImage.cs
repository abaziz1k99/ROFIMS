using MediatR;
using ViewModels;

namespace Commands.Chat
{
    /// <summary>
    /// Sets (or clears, when GroupImageFileId is null) the avatar image for a chat group. Admin-only.
    /// The actual file upload happens separately through the FileInformation endpoint — this command just
    /// records the resulting FileID against the group.
    /// </summary>
    public record SetGroupImage(
        long GroupId,
        string RequestedByUserId,
        long? GroupImageFileId
    ) : IRequest<ResultViewModel>;
}
