using rab.Models;
using System;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.NoteSheetTemplate;

namespace Handler.NoteSheetTemplate
{
    public class InsertNoteSheetTemplateHandler : IRequestHandler<InsertNoteSheetTemplate, ResultViewModel>
    {
        private readonly INoteSheetTemplate inotesheettemplate;
        public InsertNoteSheetTemplateHandler(INoteSheetTemplate _inotesheettemplate)
        {
            inotesheettemplate = _inotesheettemplate;
        }
        public async Task<ResultViewModel> Handle(InsertNoteSheetTemplate request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await inotesheettemplate.SaveAsync(request.Model);
                return data;
            }
            catch (Exception) { throw; }
        }
    }
}
