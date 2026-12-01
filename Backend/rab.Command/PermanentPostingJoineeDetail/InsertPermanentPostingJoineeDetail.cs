using MediatR; using ViewModels;
namespace Commands.PermanentPostingJoineeDetail
{ public record InsertPermanentPostingJoineeDetail(rab.Models.PermanentPostingJoineeDetail Model) : IRequest<ResultViewModel>; }
