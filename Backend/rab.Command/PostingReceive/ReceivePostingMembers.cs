using MediatR;
using ViewModels;

namespace Commands.PostingReceive;

public record ReceivePostingMemberItem(
    int PostingReceiveId,
    string JoiningDate,
    string Remarks
);

public record ReceivePostingMembersRequest(
    List<ReceivePostingMemberItem> Items,
    string ReceivedBy
) : IRequest<ResultViewModel>;
