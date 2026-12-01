using MediatR; using ViewModels;
namespace Commands.PermanentPostingJoineeDetail
{ public record DeletePermanentPostingJoineeDetail(int Id) : IRequest<ResultViewModel>; }
