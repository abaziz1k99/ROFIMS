using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.NoteSheetApproveInfo
{

	public record DeleteNoteSheetApproveInfo(Int32 NoteSheetApproveId): IRequest<ResultViewModel>;

}
