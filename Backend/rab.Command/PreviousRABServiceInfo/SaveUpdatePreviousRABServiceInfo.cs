using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PreviousRABServiceInfo
{
    public record SaveUpdatePreviousRABServiceInfo(Expression<Func<rab.Models.PreviousRABServiceInfo, bool>> expression, rab.Models.PreviousRABServiceInfo Model) : IRequest<ResultViewModel>;
}
