using System;
using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.NoteSheetTemplate
{
    public record UpdateNoteSheetTemplate(rab.Models.NoteSheetTemplate Model) : IRequest<ResultViewModel>;
}
