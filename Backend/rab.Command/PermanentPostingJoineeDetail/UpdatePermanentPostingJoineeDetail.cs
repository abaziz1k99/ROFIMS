using MediatR; using ViewModels;
namespace Commands.PermanentPostingJoineeDetail
{ public record UpdatePermanentPostingJoineeDetail(rab.Models.PermanentPostingJoineeDetail Model) : IRequest<ResultViewModel>; }
