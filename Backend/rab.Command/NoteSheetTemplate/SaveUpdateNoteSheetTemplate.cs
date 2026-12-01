using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.NoteSheetTemplate
{
    public record SaveUpdateNoteSheetTemplate(Expression<Func<rab.Models.NoteSheetTemplate, bool>> expression, rab.Models.NoteSheetTemplate Model) : IRequest<ResultViewModel>;
}
