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
    public class UpdateNoteSheetTemplateHandler : IRequestHandler<UpdateNoteSheetTemplate, ResultViewModel>
    {
        private readonly INoteSheetTemplate inotesheettemplate;
        public UpdateNoteSheetTemplateHandler(INoteSheetTemplate _inotesheettemplate)
        {
            inotesheettemplate = _inotesheettemplate;
        }
        public async Task<ResultViewModel> Handle(UpdateNoteSheetTemplate request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await inotesheettemplate.UpdateAsync(request.Model);
                return data;
            }
            catch (Exception) { throw; }
        }
    }
}
