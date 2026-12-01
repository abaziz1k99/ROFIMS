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
    public class GetNoteSheetTemplateOnKeysHandler : IRequestHandler<GetNoteSheetTemplateOnKeys, IQueryable<rab.Models.NoteSheetTemplate>>
    {
        private readonly INoteSheetTemplate inotesheettemplate;
        public GetNoteSheetTemplateOnKeysHandler(INoteSheetTemplate _inotesheettemplate)
        {
            inotesheettemplate = _inotesheettemplate;
        }
        public async Task<IQueryable<rab.Models.NoteSheetTemplate>> Handle(GetNoteSheetTemplateOnKeys request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await inotesheettemplate.FindByConditionAsync(x => x.NoteSheetTemplateId == request.NoteSheetTemplateId);
                return data;
            }
            catch (Exception) { throw; }
        }
    }
}
