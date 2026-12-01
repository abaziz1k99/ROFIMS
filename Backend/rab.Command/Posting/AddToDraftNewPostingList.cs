using MediatR;
using rab.Models;
using ViewModels;

namespace Commands.Posting;

public record AddToDraftNewPostingListRequest(
    List<PostingMemberRequest> Members,
    string CreatedBy
) : IRequest<ResultViewModel>;

public class PostingMemberRequest
{
    public int EmployeeId { get; set; }
    public string ServiceId { get; set; }
    public string RabId { get; set; }
    public string FullNameEN { get; set; }
    public string RankName { get; set; }
    public string CorpsName { get; set; }
    public string TradeName { get; set; }
    public string MotherUnitName { get; set; }
    public string JoiningDate { get; set; }
    public string RelieverServiceId { get; set; }
}
