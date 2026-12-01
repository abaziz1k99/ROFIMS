using MediatR; using System.Linq.Expressions; using ViewModels;
namespace Commands.PermanentPostingJoineeDetail
{ public record SaveUpdatePermanentPostingJoineeDetail(Expression<Func<rab.Models.PermanentPostingJoineeDetail, bool>> expression, rab.Models.PermanentPostingJoineeDetail Model) : IRequest<ResultViewModel>; }
