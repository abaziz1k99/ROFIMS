using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.MovementInfo
{

	public record DeleteMovementInfo(Int32 MovementId): IRequest<ResultViewModel>;

}
