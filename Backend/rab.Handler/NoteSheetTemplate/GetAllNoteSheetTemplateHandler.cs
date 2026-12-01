using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.NoteSheetTemplate;

namespace Handler.NoteSheetTemplate
{
    public class GetAllNoteSheetTemplateHandler : IRequestHandler<GetAllNoteSheetTemplate, IQueryable<rab.Models.NoteSheetTemplate>>
    {
        private readonly INoteSheetTemplate inotesheettemplate;
        public GetAllNoteSheetTemplateHandler(INoteSheetTemplate _inotesheettemplate)
        {
            inotesheettemplate = _inotesheettemplate;
        }
        public async Task<IQueryable<rab.Models.NoteSheetTemplate>> Handle(GetAllNoteSheetTemplate request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await inotesheettemplate.FindAllAsync();
                return data;
            }
            catch (Exception) { throw; }
        }
    }
}
