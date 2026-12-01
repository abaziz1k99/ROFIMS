using System;
using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.PreviousRABServiceInfo
{
    public record UpdatePreviousRABServiceInfo(rab.Models.PreviousRABServiceInfo Model) : IRequest<ResultViewModel>;
}
